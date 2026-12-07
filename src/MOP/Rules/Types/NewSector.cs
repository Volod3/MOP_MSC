using MSCLoader;
using UnityEngine;

namespace MOP.Rules.Types
{
internal class NewSector : Rule
{
	public Vector3 Position;

	public Vector3 Rotation;

	public Vector3 Scale;

	public string[] Whitelist;

	public NewSector(Mod mod, string filename, Vector3 Position, Vector3 Scale, Vector3 Rotation, string[] Whitelist)
		: base(mod, filename)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		this.Position = Position;
		this.Scale = Scale;
		this.Rotation = Rotation;
		this.Whitelist = Whitelist;
	}

	public override string ToString()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		return base.ToString() + string.Format(" Position: {0} Rotation: {1} Scale: {2} WhiteList: {3}", Position, Rotation, Scale, string.Join(", ", Whitelist));
	}
}
}
