using System;
using Godot;
using Raele.GodotUtils.Extensions;

namespace Raele.GodotUtils.Messages;

public abstract partial class Message : GodotObject
{
	//=================================================================================================================
	// FIELDS
	//=================================================================================================================

	private static ulong NextMessageId = 0;

	//=================================================================================================================
	// FIELDS
	//=================================================================================================================

	public readonly ulong MessageId = Message.NextMessageId++;
	public readonly DateTimeOffset Timestamp = DateTimeOffset.UtcNow;

	//=================================================================================================================
	// VIRTUALS
	//=================================================================================================================

	protected virtual Godot.Collections.Dictionary _GetDetails()
		=> this.GetMetaAsDictionary().ToGodotDictionary();
	protected virtual void _Publish()
		=> MessageBus.Singleton.Dispatch(this);

	//=================================================================================================================
	// METHODS
	//=================================================================================================================

	public override string ToString()
		=> $"{this.GetType().Name} #{this.MessageId} @ {this.Timestamp:HH:mm:ss.fff} {Json.Stringify(this._GetDetails())}";
	public void Publish()
		=> this._Publish();
}
