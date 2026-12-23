using System;
using System.Collections.Generic;
using System.Linq;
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

	protected virtual IEnumerable<KeyValuePair<Variant, Variant>> _GetDetails()
		=> this.GetMetaAsDictionary().Select(kv => new KeyValuePair<Variant, Variant>(kv.Key, kv.Value));
	protected virtual void _Publish()
		=> MessageBus.Singleton.Dispatch(this);

	//=================================================================================================================
	// METHODS
	//=================================================================================================================

	public override string ToString()
		=> $"{this.GetType().Name} #{this.MessageId} @ {this.Timestamp:HH:mm:ss.fff} {Json.Stringify(this._GetDetails().ToGodotDictionary())}";
	public void Publish()
		=> this._Publish();
}
