using System;
using System.Threading.Tasks;
using Godot;

namespace Raele.GodotUtils.Extensions;

public static class TweenExtensionMethods
{
	public const double DEFAULT_TWEEN_DURATION_SEC = 0.2;

	extension(Tween self)
	{
		public Tween AddDelay(TimeSpan delay)
		{
			self.TweenInterval(delay.TotalSeconds);
			return self;
		}
		public Tween AddDelay(double seconds)
		{
			self.TweenInterval(seconds);
			return self;
		}

		public Tween AddDelay(Task task, TimeSpan? timeout = null)
		{
			task = task.ContinueWith(_ =>
			{
				if (task.IsFaulted)
					GD.PushError(task.Exception);
				if (!task.IsCompletedSuccessfully)
					self.Kill();
				return Task.CompletedTask;
			});
			AwaitTweener tweener = self.TweenAwait(task.ToGodotTask().GetSignal(GodotTask.SignalName.Succeeded));
			if (timeout.HasValue) tweener.SetTimeout(timeout.Value.TotalSeconds);
			return self;
		}

		public Tween AddCallback(Action callback, TimeSpan? delay = null)
		{
			CallbackTweener tweener = self.TweenCallback(Callable.From(callback));
			if (delay.HasValue) tweener.SetDelay(delay.Value.TotalSeconds);
			return self;
		}

		public Tween AddCallbackTweener<[MustBeVariant] T>(
			Action<T> callback,
			T to,
			T? from = default,
			TimeSpan? duration = null,
			TimeSpan? delay = null,
			Tween.EaseType? ease = null,
			Tween.TransitionType? trans = null
		)
		{
			double durationSec = duration?.TotalSeconds ?? DEFAULT_TWEEN_DURATION_SEC;
			MethodTweener tweener = self.TweenMethod(
				Callable.From(callback),
				from: Variant.From(from ?? default),
				to: Variant.From(to),
				duration: durationSec
			);
			if (delay.HasValue) tweener.SetDelay(delay.Value.TotalSeconds);
			if (ease.HasValue) tweener.SetEase(ease.Value);
			if (trans.HasValue) tweener.SetTrans(trans.Value);
			return self;
		}

		public Tween AddPropertyTweener<[MustBeVariant] T>(
			GodotObject subject,
			NodePath property,
			T? from = default,
			bool fromCurrent = false,
			T? to = default,
			TimeSpan? duration = null,
			bool relative = false,
			Func<double, double>? interp = null,
			TimeSpan? delay = null,
			Tween.EaseType? ease = null,
			Tween.TransitionType? trans = null
		)
		{
			double durationSec = duration?.TotalSeconds ?? DEFAULT_TWEEN_DURATION_SEC;
			Variant finalVal = to != null ? Variant.From(to) : subject.Get(property.GetAsPropertyPath().ToString());
			PropertyTweener tweener = self.TweenProperty(subject, property, finalVal, durationSec);
			if (relative) tweener.AsRelative();
			if (fromCurrent) tweener.FromCurrent();
			if (from != null) tweener.From(Variant.From(from));
			if (interp != null) tweener.SetCustomInterpolator(Callable.From((double d) => interp(d)));
			if (delay.HasValue) tweener.SetDelay(delay.Value.TotalSeconds);
			if (ease.HasValue) tweener.SetEase(ease.Value);
			if (trans.HasValue) tweener.SetTrans(trans.Value);
			return self;
		}

		public Tween AddSubtweenTweener(Tween subtween/*, TimeSpan? delay = null*/)
		{
			/*SubtweenTweener tweener =*/ self.TweenSubtween(subtween);
			// if (delay.HasValue) tweener.SetDelay(delay.Value.TotalSeconds);
			return self;
		}

		public Task PlayAsync()
		{
			self.Play();
			return self.GetSignal(Tween.SignalName.Finished).WhenEmitted();
		}
	}
}
