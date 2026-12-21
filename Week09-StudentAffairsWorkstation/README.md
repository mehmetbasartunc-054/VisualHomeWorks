# KBU Student Affairs Workstation (Week 9 Lab + A1-A4)
.NET 8 Windows Forms. Open `HomeWorks.sln`, set this project as startup, F5.

## Coverage (Lab 9 contract)
1. Standard: TextBox search, ComboBox dept filter, DateTimePicker, NumericUpDown
2. Containers: TabControl (Data | Preferences), SplitContainer (grid | detail), GroupBox
3. Menus/toolbars: MenuStrip with shortcuts, ToolStrip, StatusStrip, adaptive ContextMenuStrip (right-click the grid)
4. Data: List -> BindingSource -> DataGridView + BindingNavigator
5. Dialogs: OpenFileDialog (import), SaveFileDialog (export), FontDialog, ColorDialog
6. Components: Timer clock, BackgroundWorker import with progress bar, ErrorProvider (name, GPA, e-mail), ToolTip, NotifyIcon
7. Printing: PrintDocument + PrintPreviewDialog (File > Print preview, Ctrl+P)

## A1 Complete the workstation - all phases implemented.
## A2 Validation test table (ErrorProvider on e-mail and GPA)
| Field | Input | Result |
|---|---|---|
| GPA | 3.42 | accepted |
| GPA | 0 / 4 | accepted |
| GPA | 4.01 | rejected (range) |
| GPA | -1 | rejected |
| GPA | abc / empty | rejected |
| E-mail | ayse@karabuk.edu.tr | accepted |
| E-mail | empty | accepted (optional) |
| E-mail | ayse@ | rejected |
| E-mail | ayse karabuk.edu.tr | rejected |
| E-mail | @karabuk.edu.tr | rejected |
(Decimal separator follows the Windows regional setting: use `3,42` on a Turkish locale.)
## A3 CSV round trip - File > Export CSV, then File > Import CSV. Commas/quotes/line breaks in fields are escaped; invalid lines are counted and skipped.
## A4 Report - File > Print preview: paged, uses MarginBounds, header and column titles on every page, `HasMorePages` set.

## Screenshots
Add three screenshots (main window, validation error, print preview) into a `screenshots/` folder before submitting.
