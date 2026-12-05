using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Raele.GodotUtils;

/// <summary>
/// A broker that reads items from source channels and broadcasts them to multiple forked channels.
/// </summary>
/// <remarks>
/// This class allows multiple consumers to independently read from the same source channel without interfering with
/// each other.
///
/// You can write individual data to the broker using the <see cref="Writer"/> property; or pipe a channel into it via
/// the <see cref="Read"/> method.
///
/// You can pipe several source channels into the broker simultaneously using the <see cref="Read"/> method. Cancelling
/// the operation will not cause the forked channels to complete; you must call <see cref="Complete"/> to finish them.
///
/// This class offers no queue or buffering mechanism. Data that becomes available or is written to the broker is
/// immediately delivered to the forks and not kept internally in any way. Forks made later will only receive new items
/// written after their creation. Data that is written to the broker while no forks exist will be lost.
/// </remarks>
public class ChannelBroker<T>
{
	//==================================================================================================================
	// STATICS & CONSTRUCTOR
	//==================================================================================================================

	public ChannelBroker()
	{
		this.Broker = Channel.CreateUnbounded<T>();
	}

	//==================================================================================================================
	// FIELDS
	//==================================================================================================================

	public ChannelWriter<T> Writer => this.Broker.Writer;

	private HashSet<ChannelWriter<T>> Forks = [];
	private Channel<T> Broker;

	//==================================================================================================================
	// COMPUTED PROPERTIES
	//==================================================================================================================

	public int ForkCount => this.Forks.Count;

	//==================================================================================================================
	// METHODS
	//==================================================================================================================

	/// <summary>
	/// Reads items from the specified reader and broadcasts them to all forked channels.
	///
	/// The returned task completes when the reading operation is finished (because the reader completed) or canceled
	/// (because the cancelation token was triggered).
	/// </summary>
	/// <remarks>
	/// This method reads from the specified channel reader and broadcasts all received items to the forked channels.
	/// The operation respects the provided cancellation token.
	/// </remarks>
	public async Task Read(ChannelReader<T> reader, CancellationToken token)
	{
		try {
			await foreach (T value in reader.ReadAllAsync(token))
				this.Write(value);
		}
		catch (OperationCanceledException) {}
	}

	/// <summary>
	/// Writes the specified value to all forked channels.
	/// </summary>
	public void Write(T value)
	{
		foreach (ChannelWriter<T> fork in this.Forks)
		{
			fork.TryWrite(value);
		}
	}

	/// <summary>
	/// Creates a new forked channel that will receive all items broadcasted by the broker.
	/// </summary>
	public ChannelReader<T> Fork(CancellationToken token)
	{
		if (this.Broker.Reader.Completion.IsCompleted)
			throw new InvalidOperationException($"Failed to create a fork from a {nameof(ChannelBroker<>)}. Cause: Broker is already completed.");
		Channel<T> fork = Channel.CreateUnbounded<T>();
		this.Forks.Add(fork.Writer);
		token.Register(() =>
		{
			fork.Writer.Complete();
			this.Forks.Remove(fork.Writer);
		});
		return fork.Reader;
	}

	public void Complete()
	{
		this.Broker.Writer.Complete();
		foreach (ChannelWriter<T> fork in this.Forks)
		{
			fork.Complete();
		}
	}
}
