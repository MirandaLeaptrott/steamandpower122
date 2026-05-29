using Vintagestory.API.Client;
using Vintagestory.API.Util;

namespace SteamAndPower;

public class DebugDialog : GuiDialog
{
	public override string ToggleKeyCombinationCode => "annoyingtextgui";

	public static int[] DebugValuesAngel { get; set; } = new int[3] { 1, 1, 0 };

	public static double[] DebugValuesModifiers { get; set; } = new double[3];

	public DebugDialog(ICoreClientAPI capi)
		: base(capi)
	{
		SetupDialog();
	}

	private void SetupDialog()
	{
		ElementBounds dialogBounds = ElementStdBounds.AutosizedMainDialog.WithAlignment(EnumDialogArea.CenterMiddle);
		ElementBounds textBounds = ElementBounds.Fixed(0.0, 40.0, 300.0, 100.0);
		ElementBounds angelInput = ElementBounds.Fixed(0.0, 90.0, 80.0, 30.0);
		ElementBounds input = ElementBounds.Fixed(0.0, 140.0, 80.0, 30.0);
		ElementBounds button = ElementBounds.Fixed(0.0, 200.0, 80.0, 30.0);
		ElementBounds bgBounds = ElementBounds.Fill.WithFixedPadding(GuiStyle.ElementToDialogPadding);
		bgBounds.BothSizing = ElementSizing.FitToChildren;
		bgBounds.WithChildren(textBounds, angelInput, input, button);
		base.SingleComposer = capi.Gui.CreateCompo("myAwesomeDialog", dialogBounds).AddShadedDialogBG(bgBounds).AddDialogTitleBar("Heck yeah!", OnTitleBarCloseClicked)
			.AddStaticText("This is a piece of text at the center of your screen - Enjoy!", CairoFont.WhiteDetailText(), textBounds)
			.AddTextInput(angelInput, null, CairoFont.WhiteDetailText(), "angleX")
			.AddTextInput(angelInput.RightCopy(10.0), null, CairoFont.WhiteDetailText(), "angleY")
			.AddTextInput(angelInput.RightCopy(10.0).RightCopy(10.0), null, CairoFont.WhiteDetailText(), "angleZ")
			.AddTextInput(input, null, CairoFont.WhiteDetailText(), "x")
			.AddTextInput(input.RightCopy(10.0), null, CairoFont.WhiteDetailText(), "y")
			.AddTextInput(input.RightCopy(10.0).RightCopy(10.0), null, CairoFont.WhiteDetailText(), "z")
			.AddButton("Set positions", ChangeCoords, button, CairoFont.WhiteDetailText())
			.Compose();
	}

	private bool ChangeCoords()
	{
		GuiElementTextInput angleX = base.SingleComposer.GetTextInput("angleX");
		GuiElementTextInput angleY = base.SingleComposer.GetTextInput("angleY");
		GuiElementTextInput angleZ = base.SingleComposer.GetTextInput("angleZ");
		GuiElementTextInput texinputX = base.SingleComposer.GetTextInput("x");
		GuiElementTextInput texinputY = base.SingleComposer.GetTextInput("y");
		GuiElementTextInput texinputZ = base.SingleComposer.GetTextInput("z");
		DebugValuesAngel = new int[3]
		{
			angleX.GetText().ToInt(),
			angleY.GetText().ToInt(),
			angleZ.GetText().ToInt()
		};
		DebugValuesModifiers = new double[3]
		{
			texinputX.GetText().ToDouble(),
			texinputY.GetText().ToDouble(),
			texinputZ.GetText().ToDouble()
		};
		return true;
	}

	private void OnTitleBarCloseClicked()
	{
		TryClose();
	}
}
