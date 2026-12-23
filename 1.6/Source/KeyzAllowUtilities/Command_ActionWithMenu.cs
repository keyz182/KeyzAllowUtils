#if NET10_0_OR_GREATER
using System;
using System.Collections.Generic;
using Verse;

namespace KeyzAllowUtilities;

/// <summary>A Command_Action that also has a right-click menu. 1.7 only.</summary>
public class Command_ActionWithMenu : Command_Action
{
    public Func<IEnumerable<FloatMenuOption>> menuOptions;

    public override IEnumerable<FloatMenuOption> RightClickFloatMenuOptions => menuOptions();

    // Each selected plant has its own copy of the button. The game joins the menus of grouped
    // buttons and chains options with the same label, so without this one click would run the
    // bulk order once per selected plant.
    public override bool InheritFloatMenuInteractionsFrom(Gizmo other) => false;

    /// <summary>Copies a plain command and adds a right-click menu to the copy.</summary>
    public static Command_ActionWithMenu From(Command_Action source, Func<IEnumerable<FloatMenuOption>> menuOptions) =>
        new()
        {
            menuOptions = menuOptions,
            action = source.action,
            onHover = source.onHover,
            defaultLabel = source.defaultLabel,
            defaultDesc = source.defaultDesc,
            defaultDescPostfix = source.defaultDescPostfix,
            mouseText = source.mouseText,
            icon = source.icon,
            iconAngle = source.iconAngle,
            iconProportions = source.iconProportions,
            iconTexCoords = source.iconTexCoords,
            iconDrawScale = source.iconDrawScale,
            iconOffset = source.iconOffset,
            defaultIconColor = source.defaultIconColor,
            overrideMaterial = source.overrideMaterial,
            hotKey = source.hotKey,
            activateSound = source.activateSound,
            groupKey = source.groupKey,
            groupKeyIgnoreContent = source.groupKeyIgnoreContent,
            groupable = source.groupable,
            shrinkable = source.shrinkable,
            hideMouseIcon = source.hideMouseIcon,
            tutorTag = source.tutorTag,
            alsoClickIfOtherInGroupClicked = source.alsoClickIfOtherInGroupClicked,
            Order = source.Order,
            Disabled = source.Disabled,
            disabledReason = source.disabledReason,
        };
}
#endif
