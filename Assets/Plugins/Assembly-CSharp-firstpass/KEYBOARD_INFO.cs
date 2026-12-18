using System;
using UnityEngine;

public struct KEYBOARD_INFO
{
	[NonSerialized]
	public TouchScreenKeyboardType type;

	[NonSerialized]
	public bool autoCorrect;

	[NonSerialized]
	public bool multiline;

	[NonSerialized]
	public bool secure;

	[NonSerialized]
	public bool alert;

	[NonSerialized]
	public bool hideInput;

	public int insert;
}
