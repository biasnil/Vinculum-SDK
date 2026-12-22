# Vinculum library features (Vinculum Core 1.1.1, game 1.0.65)

This file is generated from the feature table in `Vinculum.API` of each release. Do not edit it.
It lists all 103 features. `Features.IsAvailable(id)` takes the id or any path in "Other paths".

**The availability rule.** A feature is available when all of these are true:

1. The library is on (Core started it: no safe mode, "Use Mods" on, the kernel started).
2. Its part is on: `part.<Part>` is not `false` in `vinculum.core.ini`, and the part started without an error.
3. It is not turned off: `feature.<id>` (or `feature.<path>` of one of its paths) is not `false`.
4. Every game member it uses was found in this game version (column "Game members").
5. The rules in the column "Also needs".
6. At run time: its hook was installed, and its game source did not fail 20 times.

When one rule fails, only that feature is off. `Features.IsAvailable(id, out reason)` gives the reason. The
facade member then returns `Ok = false`, a fallback value or a dead handle. It never throws.

**Kinds.**

- `ActionFeature`: an action. It returns an ActionResult. A call is refused (Ok = false, with the reason) off the main thread, with no ready campaign, outside its scope, and while the AI plans (for actions that change faction state).
- `QueryFeature`: a read. It gives the fallback value (null, empty or -1) when the feature is off or the call is not on the main thread; most reads also give it outside a campaign.
- `EventFeature`: an event. It is raised on the main thread only while a campaign is live. 20 errors of its game source turn it off.
- `BeforeEventFeature`: a Before event: its handlers may change what the game does next. Values are checked; a handler that throws loses only its own changes.
- `UiFeature`: UI. Registrations work from any thread; a call that shows something needs the main thread and a scene.
- `ContentFeature`: content. Registrations work from any thread; the game work runs in the game's template load on the main thread.
- `YamlKind`: a top-level section of a YAML file (the id is not a C# member). When it is off, its sections are skipped with one WARN line. An entry that calls a feature that is off (a pause-menu button, a toast) is skipped alone, with one WARN line.
- `Feature`: other. The feature's own members say what they do when it is off.

**Runs in:** `Both` = a campaign and the skirmish from the main menu; `Campaign` = a campaign only.

## Kernel (10)

| Feature id | Other paths | Kind | Runs in | Also needs | Game members |
|---|---|---|---|---|---|
| `Query.ByTemplate` | - | QueryFeature | Both | - | 4 |
| `Query.CampaignId` | - | QueryFeature | Both | - | 0 |
| `Query.Councilors` | - | QueryFeature | Both | - | 1 |
| `Query.Date` | - | QueryFeature | Both | - | 1 |
| `Query.Days` | - | QueryFeature | Both | - | 1 |
| `Query.Factions` | - | QueryFeature | Both | - | 1 |
| `Query.IsValid` | - | QueryFeature | Both | - | 2 |
| `Query.Nations` | - | QueryFeature | Both | - | 1 |
| `Query.Player` | - | QueryFeature | Both | - | 2 |
| `Query.Regions` | - | QueryFeature | Both | - | 1 |

## Actions (31)

| Feature id | Other paths | Kind | Runs in | Also needs | Game members |
|---|---|---|---|---|---|
| `Actions.ControlPoints.Give` | `Actions.ControlPoints.CanGive` | ActionFeature | Campaign | - | 5 |
| `Actions.ControlPoints.Take` | `Actions.ControlPoints.CanTake` | ActionFeature | Campaign | - | 5 |
| `Actions.Councilors.AddAttribute` | `Actions.Councilors.CanAddAttribute` | ActionFeature | Campaign | - | 3 |
| `Actions.Councilors.AddTrait` | `Actions.Councilors.CanAddTrait` | ActionFeature | Campaign | - | 5 |
| `Actions.Councilors.AddXP` | `Actions.Councilors.CanAddXP` | ActionFeature | Campaign | - | 6 |
| `Actions.Councilors.Dismiss` | `Actions.Councilors.CanDismiss` | ActionFeature | Campaign | - | 4 |
| `Actions.Councilors.HasTrait` | - | QueryFeature | Both | - | 2 |
| `Actions.Councilors.Kill` | `Actions.Councilors.CanKill` | ActionFeature | Campaign | - | 4 |
| `Actions.Councilors.Recruit` | `Actions.Councilors.CanRecruit` | ActionFeature | Campaign | - | 11 |
| `Actions.Councilors.RemoveTrait` | `Actions.Councilors.CanRemoveTrait` | ActionFeature | Campaign | - | 4 |
| `Actions.Councilors.Retire` | `Actions.Councilors.CanRetire` | ActionFeature | Campaign | - | 4 |
| `Actions.Councilors.SetAttribute` | `Actions.Councilors.CanSetAttribute` | ActionFeature | Campaign | - | 3 |
| `Actions.Factions.RefreshIncome` | `Actions.Factions.CanRefreshIncome` | ActionFeature | Campaign | - | 2 |
| `Actions.Nations.AddCohesion` | `Actions.Nations.CanAddCohesion`, `Actions.Nations.SetCohesion`, `Actions.Nations.CanSetCohesion` | ActionFeature | Campaign | - | 2 |
| `Actions.Nations.AddDemocracy` | `Actions.Nations.CanAddDemocracy`, `Actions.Nations.SetDemocracy`, `Actions.Nations.CanSetDemocracy` | ActionFeature | Campaign | - | 2 |
| `Actions.Nations.AddEducation` | `Actions.Nations.CanAddEducation`, `Actions.Nations.SetEducation`, `Actions.Nations.CanSetEducation` | ActionFeature | Campaign | - | 2 |
| `Actions.Nations.AddGDP` | `Actions.Nations.CanAddGDP` | ActionFeature | Campaign | - | 5 |
| `Actions.Nations.AddInequality` | `Actions.Nations.CanAddInequality`, `Actions.Nations.SetInequality`, `Actions.Nations.CanSetInequality` | ActionFeature | Campaign | - | 2 |
| `Actions.Nations.AddUnrest` | `Actions.Nations.CanAddUnrest`, `Actions.Nations.SetUnrest`, `Actions.Nations.CanSetUnrest` | ActionFeature | Campaign | - | 2 |
| `Actions.Nations.ScaleGDP` | `Actions.Nations.CanScaleGDP` | ActionFeature | Campaign | - | 5 |
| `Actions.Research.AddResearch` | `Actions.Research.CanAddResearch` | ActionFeature | Campaign | - | 1 |
| `Actions.Research.FinishTech` | `Actions.Research.CanFinishTech`, `Actions.Research.CompleteSlot`, `Actions.Research.CanCompleteSlot` | ActionFeature | Campaign | - | 13 |
| `Actions.Research.GrantProject` | `Actions.Research.CanGrantProject` | ActionFeature | Campaign | - | 13 |
| `Actions.Resources.Add` | `Actions.Resources.CanAdd` | ActionFeature | Campaign | - | 4 |
| `Actions.Resources.Set` | `Actions.Resources.CanSet` | ActionFeature | Campaign | - | 3 |
| `Actions.Resources.Spend` | `Actions.Resources.CanSpend` | ActionFeature | Campaign | - | 3 |
| `Actions.Time.IsPaused` | - | QueryFeature | Both | - | 2 |
| `Actions.Time.Pause` | `Actions.Time.CanPause` | ActionFeature | Both | - | 3 |
| `Actions.Time.Resume` | `Actions.Time.CanResume` | ActionFeature | Both | - | 4 |
| `Actions.Time.SetSpeed` | `Actions.Time.CanSetSpeed` | ActionFeature | Both | - | 6 |
| `Actions.Time.SpeedIndex` | - | QueryFeature | Both | - | 2 |

## GameEvents (16)

| Feature id | Other paths | Kind | Runs in | Also needs | Game members |
|---|---|---|---|---|---|
| `GameEvents.BeforeMissionOutcome` | `GameEvents.OnBeforeMissionOutcome` | BeforeEventFeature | Campaign | - | 5 |
| `GameEvents.ControlPointChanged` | `GameEvents.OnControlPointChanged` | EventFeature | Campaign | - | 6 |
| `GameEvents.ControlPointGained` | `GameEvents.OnControlPointGained` | EventFeature | Campaign | - | 6 |
| `GameEvents.ControlPointLost` | `GameEvents.OnControlPointLost` | EventFeature | Campaign | - | 6 |
| `GameEvents.CouncilorTraitGained` | `GameEvents.OnCouncilorTraitGained` | EventFeature | Campaign | - | 4 |
| `GameEvents.CouncilorTraitLost` | `GameEvents.OnCouncilorTraitLost` | EventFeature | Campaign | - | 3 |
| `GameEvents.Define` | `GameEvents.Raise`, `GameEvents.On` | Feature | Both | - | 0 |
| `GameEvents.MissionPhaseEnded` | `GameEvents.OnMissionPhaseEnded` | EventFeature | Campaign | - | 3 |
| `GameEvents.MissionPhaseStarted` | `GameEvents.OnMissionPhaseStarted` | EventFeature | Campaign | - | 3 |
| `GameEvents.Names` | `GameEvents.Find`, `GameEvents.Subscribe` | Feature | Both | - | 0 |
| `GameEvents.NewQuarter` | `GameEvents.OnNewQuarter` | EventFeature | Campaign | - | 2 |
| `GameEvents.NewYear` | `GameEvents.OnNewYear` | EventFeature | Campaign | - | 2 |
| `GameEvents.ObjectiveCompleted` | `GameEvents.OnObjectiveCompleted` | EventFeature | Campaign | - | 5 |
| `GameEvents.ObjectiveUnlocked` | `GameEvents.OnObjectiveUnlocked` | EventFeature | Campaign | - | 4 |
| `GameEvents.TechGranted` | `GameEvents.OnTechGranted` | EventFeature | Campaign | - | 0 |
| `GameEvents.Timers.After` | `GameEvents.Timers.AfterHours`, `GameEvents.Timers.Every`, `GameEvents.Timers.AtDate`, `GameEvents.Timers.Cancel`, `GameEvents.Timers.Pending`, `GameEvents.Timers.On` | Feature | Campaign | - | 2 |

## Content (13)

| Feature id | Other paths | Kind | Runs in | Also needs | Game members |
|---|---|---|---|---|---|
| `Content.All` | `Content.Count`, `Content.Where` | QueryFeature | Both | - | 1 |
| `Content.Clone` | - | ContentFeature | Both | - | 4 |
| `Content.Conditions.Register` | - | ContentFeature | Both | - | 3 |
| `Content.Conflicts` | - | ContentFeature | Both | - | 3 |
| `Content.Effects.RegisterInstant` | - | ContentFeature | Campaign | - | 2 |
| `Content.Find` | `Content.Exists`, `Content.FindAnyType` | QueryFeature | Both | - | 1 |
| `Content.NarrativeEvents.EnsureInSave` | - | ContentFeature | Campaign | - | 7 |
| `Content.Patch` | - | ContentFeature | Both | - | 3 |
| `Content.Register` | `Content.RegisterMany`, `Content.RegisterFile`, `Content.Registrations` | ContentFeature | Both | - | 15 |
| `Content.SaveGuard.Report` | - | ContentFeature | Campaign | - | 14 |
| `Content.Set` | `Content.Scale`, `Content.Add`, `Content.AddToList`, `Content.RemoveFromList`, `Content.Clear` | ContentFeature | Both | - | 4 |
| `Content.Text.Set` | `Content.Text.SetMany`, `Content.Text.LoadFile` | ContentFeature | Both | - | 2 |
| `Content.Validate` | - | ContentFeature | Both | - | 1 |

## UI (20)

| Feature id | Other paths | Kind | Runs in | Also needs | Game members |
|---|---|---|---|---|---|
| `UI.Dialog.Info` | `UI.Dialog.Confirm`, `UI.Dialog.Choice` | UiFeature | Both | UI.Layer.Root available | 0 |
| `UI.Hotkeys.Register` | `UI.Hotkeys.Conflicts` | UiFeature | Both | UI.Layer.Root available | 7 |
| `UI.Input.BlockGameKeys` | `UI.Input.RestoreGameKeys` | UiFeature | Both | - | 5 |
| `UI.Input.IsPointerOverUI` | - | QueryFeature | Both | - | 2 |
| `UI.Input.IsTyping` | - | QueryFeature | Both | - | 0 |
| `UI.IsSuspended` | `UI.SuspendReason` | UiFeature | Both | UI.Layer.Root available | 4 |
| `UI.Layer.Root` | `UI.Layer.IsReady` | UiFeature | Both | - | 16 |
| `UI.MainMenu.AddButton` | - | UiFeature | Both | UI.Layer.Root available | 15 |
| `UI.MainMenuReady` | `UI.OnMainMenuReady`, `UI.CampaignUIReady`, `UI.OnCampaignUIReady`, `UI.SceneLeaving`, `UI.OnSceneLeaving`, `UI.Scene` | UiFeature | Both | UI.Layer.Root available | 0 |
| `UI.ModList.Open` | - | UiFeature | Both | UI.Layer.Root available | 0 |
| `UI.Notify.Alert` | `UI.Notify.CanAlert` | ActionFeature | Campaign | - | 13 |
| `UI.PauseMenu.AddButton` | - | UiFeature | Both | UI.Layer.Root available | 2 |
| `UI.Settings.CanSaveAndReload` | - | ActionFeature | Campaign | - | 17 |
| `UI.Settings.For` | `UI.Settings.Open`, `UI.Settings.Changed`, `UI.Settings.OnChanged`, `UI.Settings.Rows`, `UI.Settings.ResetAll`, `UI.Settings.Profiles.List`, `UI.Settings.Profiles.Current`, `UI.Settings.Profiles.SaveAs`, `UI.Settings.Profiles.Load`, `UI.Settings.Profiles.Delete` | UiFeature | Both | UI.Layer.Root available | 0 |
| `UI.Text.Get` | `UI.Text.Has` | UiFeature | Both | - | 2 |
| `UI.Theme.HeaderFont` | `UI.Theme.BodyFont`, `UI.Theme.TextColor`, `UI.Theme.HeadingColor`, `UI.Theme.LightColor`, `UI.Theme.DimColor`, `UI.Theme.HighlightColor`, `UI.Theme.PositiveColor`, `UI.Theme.NegativeColor`, `UI.Theme.Green`, `UI.Theme.Red`, `UI.Theme.Highlight`, `UI.Theme.Dim`, `UI.Theme.Icon` | UiFeature | Both | - | 9 |
| `UI.Toast` | - | UiFeature | Both | UI.Layer.Root available | 0 |
| `UI.Tooltip.Add` | - | UiFeature | Both | - | 3 |
| `UI.Widgets.Panel` | - | UiFeature | Both | UI.Layer.Root available | 6 |
| `UI.Window` | - | UiFeature | Both | UI.Layer.Root available | 5 |

## Yaml (13)

| Feature id | Other paths | Kind | Runs in | Also needs | Game members |
|---|---|---|---|---|---|
| `Content.Yaml.Files` | - | Feature | Both | - | 0 |
| `Content.Yaml.Parse` | `Content.Yaml.Load` | Feature | Both | - | 0 |
| `Content.Yaml.RegisterHandler` | - | Feature | Both | - | 0 |
| `Yaml.Add` | - | YamlKind | Both | part Content on; Content.Register available | 3 |
| `Yaml.Alerts` | - | YamlKind | Both | part UI on | 1 |
| `Yaml.Buttons` | - | YamlKind | Both | part UI on | 1 |
| `Yaml.Clone` | - | YamlKind | Both | part Content on; Content.Clone available | 3 |
| `Yaml.Disable` | - | YamlKind | Both | part Content on; Content.Register available | 1 |
| `Yaml.Hotkeys` | - | YamlKind | Both | part UI on; UI.Hotkeys.Register available | 1 |
| `Yaml.Patch` | - | YamlKind | Both | part Content on; Content.Set available | 3 |
| `Yaml.Settings` | - | YamlKind | Both | part UI on; UI.Settings.For available | 1 |
| `Yaml.Text` | - | YamlKind | Both | part Content on; Content.Text.Set available | 1 |
| `Yaml.Timers` | - | YamlKind | Both | part GameEvents on; GameEvents.Timers.After available | 1 |
