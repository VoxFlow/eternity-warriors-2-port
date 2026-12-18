using System;

[AttributeUsage(AttributeTargets.Field)]
public class AnchorAttribute : Attribute
{
	public string TargetIdField;

	public AnchorAttribute()
	{
	}

	public AnchorAttribute(string targetIdField)
	{
		TargetIdField = targetIdField;
	}
}
