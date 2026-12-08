using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Resources;

namespace Microsoft.Phone.Controls;

internal static class Transitions
{
	private static Dictionary<string, string> _storyboardXamlCache;

	private static ITransition GetEnumStoryboard<T>(UIElement element, string name, T mode)
	{
		string name2 = name + Enum.GetName(typeof(T), mode);
		Storyboard storyboard = GetStoryboard(name2);
		if (storyboard == null)
		{
			return null;
		}
		Storyboard.SetTarget((Timeline)(object)storyboard, (DependencyObject)(object)element);
		return new Transition(element, storyboard);
	}

	private static Storyboard GetStoryboard(string name)
	{
		if (_storyboardXamlCache == null)
		{
			_storyboardXamlCache = new Dictionary<string, string>();
		}
		string text = null;
		if (_storyboardXamlCache.ContainsKey(name))
		{
			text = _storyboardXamlCache[name];
		}
		else
		{
			string uriString = "/Microsoft.Phone.Controls.Toolkit;component/Transitions/Storyboards/" + name + ".xaml";
			Uri uri = new Uri(uriString, UriKind.Relative);
			StreamResourceInfo resourceStream = Application.GetResourceStream(uri);
			using StreamReader streamReader = new StreamReader(resourceStream.Stream);
			text = streamReader.ReadToEnd();
			_storyboardXamlCache[name] = text;
		}
		object obj = XamlReader.Load(text);
		return (Storyboard)((obj is Storyboard) ? obj : null);
	}

	public static ITransition Roll(UIElement element)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		Storyboard storyboard = GetStoryboard("Roll");
		Storyboard.SetTarget((Timeline)(object)storyboard, (DependencyObject)(object)element);
		PlaneProjection val = new PlaneProjection();
		val.CenterOfRotationX = 0.5;
		val.CenterOfRotationY = 0.5;
		element.Projection = (Projection)(object)val;
		return new Transition(element, storyboard);
	}

	public static ITransition Rotate(UIElement element, RotateTransitionMode rotateTransitionMode)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		if (!Enum.IsDefined(typeof(RotateTransitionMode), rotateTransitionMode))
		{
			throw new ArgumentOutOfRangeException("rotateTransitionMode");
		}
		PlaneProjection val = new PlaneProjection();
		val.CenterOfRotationX = 0.5;
		val.CenterOfRotationY = 0.5;
		element.Projection = (Projection)(object)val;
		return GetEnumStoryboard(element, "Rotate", rotateTransitionMode);
	}

	public static ITransition Slide(UIElement element, SlideTransitionMode slideTransitionMode)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		if (!Enum.IsDefined(typeof(SlideTransitionMode), slideTransitionMode))
		{
			throw new ArgumentOutOfRangeException("slideTransitionMode");
		}
		element.RenderTransform = (Transform)new TranslateTransform();
		return GetEnumStoryboard(element, string.Empty, slideTransitionMode);
	}

	public static ITransition Swivel(UIElement element, SwivelTransitionMode swivelTransitionMode)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		if (!Enum.IsDefined(typeof(SwivelTransitionMode), swivelTransitionMode))
		{
			throw new ArgumentOutOfRangeException("swivelTransitionMode");
		}
		element.Projection = (Projection)new PlaneProjection();
		return GetEnumStoryboard(element, "Swivel", swivelTransitionMode);
	}

	public static ITransition Turnstile(UIElement element, TurnstileTransitionMode turnstileTransitionMode)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		if (!Enum.IsDefined(typeof(TurnstileTransitionMode), turnstileTransitionMode))
		{
			throw new ArgumentOutOfRangeException("turnstileTransitionMode");
		}
		PlaneProjection val = new PlaneProjection();
		val.CenterOfRotationX = 0.0;
		element.Projection = (Projection)(object)val;
		return GetEnumStoryboard(element, "Turnstile", turnstileTransitionMode);
	}
}
