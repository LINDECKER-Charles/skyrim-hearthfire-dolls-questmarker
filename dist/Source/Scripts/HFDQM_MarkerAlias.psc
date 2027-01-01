; Hearthfire Dolls Quest Markers
; Copyright (C) 2027 LINDECKER Charles
;
; This program is free software: you can redistribute it and/or modify it under the terms of the GNU General
; Public License as published by the Free Software Foundation, either version 3 of the License, or (at your
; option) any later version. This program is distributed in the hope that it will be useful, but WITHOUT ANY
; WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the
; GNU General Public License for more details: <https://www.gnu.org/licenses/>.

Scriptname HFDQM_MarkerAlias extends ReferenceAlias
{One per doll of a doll quest: holds the reference the marker of its objective points to.}

HFDQM_Tracker Property Tracker Auto

; The marker stands on its anchor, or already on the doll. Near the player the game loads the cell, and the doll with it.
Event OnCellAttach()
	Tracker.OnMarkerNear()
EndEvent
