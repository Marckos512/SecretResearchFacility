# Requirement Traceability Matrix

## Secret Research Facility
COMP2400 - Adventure Game Capstone

## Verification Results

Date: December 11, 2026

- Package restoration: Successful.
- Compilation: Successful.
- Automated tests: 10 passed, 0 failed.
- Game execution: Successful.

Status definitions:
- Verified: Confirmed through testing.
- Partial: Some behavior confirmed.
- Pending: Additional verification required.

## Functional Requirements

| Requirement | Status | Evidence |
|---|---|---|
| AGB-FR-001 Dungeon Rooms | Partial | World.cs / Room / Manual navigation |
| AGB-FR-002 Room Description | Verified | LOOK / Manual gameplay |
| AGB-FR-003 Movement | Verified | GO / Manual gameplay |
| AGB-FR-004 Invalid Movement | Pending | Program.cs / Game.Step |
| AGB-FR-005 Dark Rooms | Verified | Manual darkness testing |
| AGB-FR-006 Grue Hazard | Partial | Program.cs / Darkness mechanics |
| AGB-FR-007 Lamp Effect | Partial | World.cs / Lamp / Manual testing |
| AGB-FR-008 Room Items | Verified | LOOK / Manual gameplay |
| AGB-FR-009 Take Item | Verified | TAKE / Manual gameplay |
| AGB-FR-010 Inventory | Verified | INVENTORY / Manual gameplay |
| AGB-FR-011 Drop Item | Verified | DROP / Manual gameplay |
| AGB-FR-012 Use Item | Partial | USE / Lamp testing |
| AGB-FR-013 Different Item Behavior | Pending | World.cs / Item |
| AGB-FR-014 Locked Objects | Pending | World.cs / Lockable |
| AGB-FR-015 Compatible Keys | Pending | World.cs / Lockable |
| AGB-FR-016 Openable Objects | Pending | World.cs / Lockable |
| AGB-FR-017 Interaction | Pending | World.cs / Lever |
| AGB-FR-018 Room Creatures | Pending | World.cs / Goblin |
| AGB-FR-019 Creature Behavior | Pending | World.cs / Goblin |
| AGB-FR-020 Creature Consequences | Pending | World.cs / Goblin / Player |
| AGB-FR-021 Treasure Chest | Pending | World.cs / Lockable |
| AGB-FR-022 Treasure Access | Pending | Program.cs / Game.Step |
| AGB-FR-023 Victory | Pending | Program.cs / Game.Won |
| AGB-FR-024 Defeat | Pending | Program.cs / Game.Ended |
| AGB-FR-025 Quit | Pending | Program.cs / QUIT |

## Game Rules

| Requirement | Status | Evidence |
|---|---|---|
| AGB-RULE-001 Object Location | Partial | World.cs / Room / Item |
| AGB-RULE-002 Inventory Transfer | Partial | TAKE / DROP / Manual testing |
| AGB-RULE-003 State Changes Persist | Pending | World.cs / GameplayTests.cs |
| AGB-RULE-004 Capability Differences | Pending | World.cs / Program.cs |
| AGB-RULE-005 Distinct Behavior | Pending | World.cs / Item |

## Non-Functional Requirements

| Requirement | Status | Evidence |
|---|---|---|
| AGB-NFR-001 Text Interface | Verified | Console gameplay |
| AGB-NFR-002 Clear Feedback | Partial | Manual command testing |
| AGB-NFR-003 Robust Input Handling | Partial | Invalid command testing |
| AGB-NFR-004 Deterministic Demonstration | Pending | DEMO.MD |
| AGB-NFR-005 Buildability | Partial | Local restore, build and 10 passing tests |
| AGB-NFR-006 Context-Sensitive Narrative Feedback | Pending | Program.cs / World.cs |