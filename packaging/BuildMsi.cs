// Compiled in a temporary directory by Build-Msi.ps1. Only Windows components are required.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

internal static class BuildMsi
{
    const string Product = "拾光计划 · Shiguang", Version = "1.7.0";
    const string ProductCode = "{8F604E26-D12F-4CAD-B417-8FE81515D170}";
    const string Product160 = "{5565F075-8EE1-475B-B039-406330DE9307}";
    const string Product150 = "{A826BA09-86D8-45EE-9347-D0F1E17615F1}";
    const string Product140 = "{28483598-D0DB-4C7E-9F57-C382836222B6}";
    const string Product130 = "{409F9188-6681-421F-942F-E398B71AD81F}";
    const string Product120 = "{37F879E6-03CD-404A-8127-D192BA5A8557}";
    const string Product110 = "{75B62A01-24C1-4436-8C4F-99448EA0946C}";
    const string Product100 = "{579CF365-2B10-43FF-82CC-C0C2E11A3457}";
    const string UpgradeCode = "{CC856CA0-346F-4EF2-A057-89234E2B1A96}";
    const string App = "Shiguang.exe", Cab = "Shiguang.cab";
    const string StartupKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string Marker = @"Software\Shiguang\Installer\" + ProductCode;
    const string StartupValue = "ShiguangPlanner";
    const string Upgrading = "NOT Installed AND SG_PREVIOUS";
    const string UpgradingLegacy = Upgrading + " AND (SG_PREVIOUS ~>< \"" + Product100 + "\")";
    const string Removing = "Installed AND NOT UPGRADINGPRODUCTCODE AND ($Program=2) AND (?Program=3)";
    const string InspectStartup = "(" + Removing + ") OR (" + UpgradingLegacy + ")";
    const string MatchesCommand = "SG_RUN_COMMAND AND (SG_RUN_COMMAND ~= InstalledCommand)";
    const string RestoreStartup = UpgradingLegacy + " AND " + MatchesCommand;
    const string UseRunKey = "(" + InspectStartup + ") AND " + MatchesCommand;
    const string SupportedVersion = "Installed OR NOT SG_NEWER";
    static readonly string Package = Path.GetFullPath("Shiguang-Setup.msi");
    static readonly string Icon = Path.GetFullPath("Shiguang.ico");
    static readonly Dictionary<string, string> Queries = new Dictionary<string, string>();
    static dynamic Installer, Db;

    static int Main(string[] args)
    {
        try {
            Installer = Activator.CreateInstance(Type.GetTypeFromProgID("WindowsInstaller.Installer"));
            Installer.UILevel = 2; // Suppress system dialogs during package authoring and costing.
            if (args[0] == "build") Build();
            else if (args[0] == "verify") Verify();
            else throw new ArgumentException("Unknown command");
            return 0;
        } catch (Exception error) {
            Console.Error.WriteLine(error);
            if (Installer != null) {
                dynamic record = Installer.LastErrorRecord();
                if (record != null) Console.Error.WriteLine(record.FormatText());
            }
            return 1;
        }
    }

    // IDT headers describe table schemas. COM records carry the Unicode strings and binary data.
    static void Import(string name, string contents)
    {
        File.WriteAllText(name + ".idt", contents, Encoding.ASCII);
        Db.Import(Environment.CurrentDirectory, name + ".idt");
    }

    static string Quote(string key) { return (char)96 + key + (char)96; }
    static void Table(string name, int primaryKeys, string spec)
    {
        var fields = spec.Split(' ').Select(f => f.Split(':')).ToArray();
        var names = fields.Select(f => f[0]).ToArray();
        Import(name, string.Join("\t", names) + "\r\n" +
            string.Join("\t", fields.Select(f => f[1])) + "\r\n" +
            name + "\t" + string.Join("\t", names.Take(primaryKeys)) + "\r\n");
        Queries[name] = "INSERT INTO " + Quote(name) + " (" + string.Join(",", names.Select(Quote)) +
            ") VALUES (" + string.Join(",", names.Select(x => "?")) + ")";
    }

    static void Add(string table, params object[] fields)
    {
        dynamic record = Installer.CreateRecord(fields.Length);
        for (int i = 0; i < fields.Length; i++) {
            object value = fields[i];
            if (value is int) record.IntegerData[i + 1] = (int)value;
            else if (value is FileInfo) record.SetStream(i + 1, ((FileInfo)value).FullName);
            else if (value != null) record.StringData[i + 1] = (string)value;
        }
        dynamic view = Db.OpenView(Queries[table]);
        try { view.Execute(record); }
        finally { view.Close(); }
    }

    static void Build()
    {
        Db = Installer.OpenDatabase(Package, 3);
        Import("_ForceCodepage", "\r\n\r\n936\t_ForceCodepage\r\n");
        dynamic summary = Db.SummaryInformation[20];
        summary.Property[1] = 936;
        summary.Property[2] = "安装程序 / Installer";
        summary.Property[3] = Product;
        summary.Property[4] = Product;
        summary.Property[7] = "Intel;2052";
        summary.Property[9] = Guid.NewGuid().ToString("B").ToUpperInvariant();
        summary.Property[14] = 500;
        summary.Property[15] = 10; // Compressed, no elevated privileges required.
        summary.Property[18] = "Shiguang";
        summary.Persist();

        Table("Property", 1, "Property:s72 Value:l0");
        Add("Property", "ProductCode", ProductCode);
        Add("Property", "UpgradeCode", UpgradeCode);
        Add("Property", "ProductLanguage", "2052");
        Add("Property", "ProductName", Product);
        Add("Property", "ProductVersion", Version);
        Add("Property", "Manufacturer", Product);
        Add("Property", "ARPPRODUCTICON", App);
        Add("Property", "ARPNOMODIFY", "1");
        Add("Property", "DefaultUIFont", "NormalFont");
        // No ALLUSERS property. User profile folders and HKCU keys belong to the current user.
        Table("Directory", 1, "Directory:s72 Directory_Parent:S72 DefaultDir:l255");
        Add("Directory", "TARGETDIR", null, "SourceDir");
        Add("Directory", "LocalAppDataFolder", "TARGETDIR", ".");
        Add("Directory", "UserPrograms", "LocalAppDataFolder", "Programs");
        Add("Directory", "INSTALLFOLDER", "UserPrograms", "Shiguang");
        Add("Directory", "DesktopFolder", "TARGETDIR", ".");
        Add("Directory", "ProgramMenuFolder", "TARGETDIR", ".");
        Table("Feature", 1, "Feature:s38 Feature_Parent:S38 Title:L64 Description:L255 Display:I2 Level:i2 Directory_:S72 Attributes:i2");
        Add("Feature", "Core", null, Product, null, 1, 1, "INSTALLFOLDER", 0);
        Table("Component", 1, "Component:s72 ComponentId:S38 Directory_:s72 Attributes:i2 Condition:S255 KeyPath:S72");
        Table("FeatureComponents", 2, "Feature_:s38 Component_:s72");
        Table("Registry", 1, "Registry:s72 Root:i2 Key:l255 Name:L255 Value:L0 Component_:s72");
        Component("Program", "{AE47716C-E7AF-4205-AA44-164CB1C19787}", "INSTALLFOLDER");
        Component("Desktop", "{EFBF96FF-9164-4B93-A5D3-8991E7690B36}", "DesktopFolder");
        Component("Menu", "{3E01DB55-2DED-4949-A596-2BDA94078511}", "ProgramMenuFolder");
        Table("RemoveFile", 1, "FileKey:s72 Component_:s72 FileName:L255 DirProperty:s72 InstallMode:i2");
        Add("RemoveFile", "EmptyInstallFolder", "Program", null, "INSTALLFOLDER", 2);
        Table("File", 1, "File:s72 Component_:s72 FileName:l255 FileSize:i4 Version:S72 Language:S20 Attributes:I2 Sequence:i2");
        var source = new FileInfo(App);
        var vi = FileVersionInfo.GetVersionInfo(source.FullName);
        string version = vi.FileVersion == null ? null : string.Format("{0}.{1}.{2}.{3}",
            vi.FileMajorPart, vi.FileMinorPart, vi.FileBuildPart, vi.FilePrivatePart);
        if (version != Version + ".0")
            throw new InvalidDataException("Expected " + App + " " + Version + ".0, got " + version);
        Add("File", App, "Program", App, checked((int)source.Length), version, null, 16896, 1);
        Table("Media", 1, "DiskId:i2 LastSequence:i2 DiskPrompt:L64 Cabinet:S255 VolumeLabel:S32 Source:S72");
        Add("Media", 1, 1, null, "#" + Cab, null, null);
        Queries["_Streams"] = "INSERT INTO " + Quote("_Streams") + " (" + Quote("Name") +
            "," + Quote("Data") + ") VALUES (?,?)";
        Add("_Streams", Cab, new FileInfo(Cab));
        Table("Icon", 1, "Name:s72 Data:v0");
        Add("Icon", App, new FileInfo(Icon));
        Table("Shortcut", 1, "Shortcut:s72 Directory_:s72 Name:l128 Component_:s72 Target:s72 Arguments:S255 Description:L255 Hotkey:I2 Icon_:S72 IconIndex:I2 ShowCmd:I2 WkDir:S72");
        Shortcut("Desktop", "DesktopFolder");
        Shortcut("Menu", "ProgramMenuFolder");
        Sequences();
        Upgrade();
        StartupCleanup();
        Dialogs();
        Db.Commit();
    }

    static void Component(string id, string guid, string directory)
    {
        Add("Component", id, guid, directory, 4, null, "Key" + id);
        Add("Registry", "Key" + id, 1, @"Software\Shiguang\Installer", id, Version, id);
        Add("FeatureComponents", "Core", id);
    }

    static void Shortcut(string component, string directory)
    {
        Add("Shortcut", component + "Link", directory, "SGPLAN|" + Product, component,
            "[#" + App + "]", null, Product, null, null, null, 1, "INSTALLFOLDER");
    }

    static void Upgrade()
    {
        // Keep the 1.0 product family, per-user scope, component GUIDs and target paths.
        // Detect newer versions without removing them. The null Remove field selects ALL.
        Add("Property", "SecureCustomProperties", "SG_PREVIOUS;SG_NEWER");
        Table("Upgrade", 5, "UpgradeCode:s38 VersionMin:S20 VersionMax:S20 Language:S255 Attributes:i4 Remove:S255 ActionProperty:s72");
        Add("Upgrade", UpgradeCode, "1.0.0", Version, null, 256, null, "SG_PREVIOUS");
        Add("Upgrade", UpgradeCode, Version, null, null, 258, null, "SG_NEWER");
        Table("LaunchCondition", 1, "Condition:s255 Description:l255");
        Add("LaunchCondition", SupportedVersion, "已安装相同或更高版本的拾光计划，无需重复安装。\r\nThis version of Shiguang or a newer one is already installed.");
        foreach (string sequence in new[] { "InstallUISequence", "InstallExecuteSequence" }) {
            Add(sequence, "FindRelatedProducts", "NOT Installed", 25);
            Add(sequence, "LaunchConditions", null, 100);
        }
        // Inside the installation transaction, before ProcessComponents generates script.
        Add("InstallExecuteSequence", "RemoveExistingProducts", Upgrading, 1510);
    }

    static void StartupCleanup()
    {
        // A fresh install or repair only writes an inert marker. The 1.0 uninstaller
        // would delete a matching Run entry even during an upgrade, so snapshot that
        // command before RemoveExistingProducts, and restore it with WriteRegistryValues.
        // Only exact matches qualify. Never touch a portable copy or a modified command.
        // All releases since 1.1 honor UPGRADINGPRODUCTCODE, so only read or
        // rewrite Run when the list of previous products includes 1.0.
        Add("Property", "RemovalKey", Marker);
        Add("Property", "MarkerData", Version);
        Add("Registry", "StartupMarker", 1, "[RemovalKey]", StartupValue, "[MarkerData]", "Program");
        Add("Registry", "ClearMarker", 1, Marker, "-", null, "Program");
        Table("Signature", 1, "Signature:s72 FileName:s255 MinVersion:S20 MaxVersion:S20 MinSize:I4 MaxSize:I4 MinDate:I4 MaxDate:I4 Languages:S255");
        Table("RegLocator", 1, "Signature_:s72 Root:i2 Key:s255 Name:S255 Type:I2");
        Add("RegLocator", "RunValue", 1, StartupKey, StartupValue, 2);
        Table("AppSearch", 2, "Property:s72 Signature_:s72");
        Add("AppSearch", "SG_RUN_COMMAND", "RunValue");
        Table("CustomAction", 1, "Action:s72 Type:i2 Source:S72 Target:S0");
        Add("CustomAction", "ExpectedCommand", 51, "InstalledCommand", "\"[INSTALLFOLDER]" + App + "\"");
        Add("CustomAction", "PreserveRunCommand", 51, "MarkerData", "[SG_RUN_COMMAND]");
        Add("CustomAction", "ChooseRunKey", 51, "RemovalKey", StartupKey);
        Add("InstallExecuteSequence", "AppSearch", InspectStartup, 1410);
        Add("InstallExecuteSequence", "ExpectedCommand", InspectStartup, 1420);
        Add("InstallExecuteSequence", "PreserveRunCommand", RestoreStartup, 1430);
        Add("InstallExecuteSequence", "ChooseRunKey", UseRunKey, 1440);
    }

    static void Sequences()
    {
        const string columns = "Action:s72 Condition:S255 Sequence:I2";
        const string setup = "InstallExecuteSequence", ui = "InstallUISequence", admin = "AdminExecuteSequence";
        foreach (var seq in new[] { setup, ui, admin }) {
            Table(seq, 1, columns);
            Add(seq, "CostInitialize", null, 800);
            Add(seq, "FileCost", null, 900);
            Add(seq, "CostFinalize", null, 1000);
            if (seq == ui) continue;
            Add(seq, "InstallValidate", null, 1400);
            Add(seq, "InstallInitialize", null, 1500);
            Add(seq, "InstallFiles", null, 4000);
            Add(seq, "InstallFinalize", null, 6600);
        }
        Add(admin, "InstallAdminPackage", null, 3900);
        Add(setup, "ProcessComponents", null, 1600);
        Add(setup, "UnpublishFeatures", null, 1800);
        Add(setup, "RemoveRegistryValues", null, 2600);
        Add(setup, "RemoveShortcuts", null, 3200);
        Add(setup, "RemoveFiles", null, 3500);
        Add(setup, "RemoveFolders", null, 3600);
        Add(setup, "CreateFolders", null, 3700);
        Add(setup, "CreateShortcuts", null, 4500);
        Add(setup, "WriteRegistryValues", null, 5000);
        Add(setup, "RegisterUser", null, 6000);
        Add(setup, "RegisterProduct", null, 6100);
        Add(setup, "PublishFeatures", null, 6300);
        Add(setup, "PublishProduct", null, 6400);
        Add(ui, "Welcome", "NOT Installed AND NOT SG_PREVIOUS", 1100);
        Add(ui, "UpdateWelcome", Upgrading, 1120);
        Add(ui, "Maintenance", "Installed AND NOT REMOVE AND NOT REINSTALL AND NOT PATCH", 1150);
        Add(ui, "ExecuteAction", null, 1300);
        Add(ui, "Complete", "NOT (REMOVE~=\"ALL\" OR (&Core=2))", -1);
    }

    static void Dialogs()
    {
        Table("Binary", 1, "Name:s72 Data:v0");
        Add("Binary", "AppIcon", new FileInfo(Icon));
        Table("TextStyle", 1, "TextStyle:s72 FaceName:s32 Size:i2 Color:I4 StyleBits:I2");
        Add("TextStyle", "NormalFont", "Microsoft YaHei UI", 9, null, 0);
        Add("TextStyle", "EnglishFont", "Segoe UI", 9, null, 0);
        Add("TextStyle", "HeaderFont", "Microsoft YaHei UI", 13, 0x594322, 1);
        Table("Dialog", 1, "Dialog:s72 HCentering:i2 VCentering:i2 Width:i2 Height:i2 Attributes:I4 Title:L128 Control_First:s50 Control_Default:S50 Control_Cancel:S50");
        Table("Control", 2, "Dialog_:s72 Control:s50 Type:s20 X:i2 Y:i2 Width:i2 Height:i2 Attributes:I4 Property:S50 Text:L0 Control_Next:S50 Help:L50");
        Table("ControlEvent", 5, "Dialog_:s72 Control_:s50 Event:s50 Argument:s255 Condition:S255 Ordering:I2");
        Dialog("Welcome", "安装拾光计划 / Install Shiguang",
            "为当前用户安装 [ProductVersion]，并在桌面和开始菜单创建快捷方式。",
            "Install [ProductVersion] for your Windows account and add shortcuts to the desktop and Start menu.",
            "安装位置 / Install location\r\n[INSTALLFOLDER]", "Install", "Cancel");
        Button("Welcome", "Install", "安装 / Install", 1, "Cancel", "Return");
        Button("Welcome", "Cancel", "取消 / Cancel", 2, "Install", "Exit");

        const string exitFirst = "请先从系统托盘退出拾光计划。\r\nQuit Shiguang from the system tray first.";
        Dialog("UpdateWelcome", "更新拾光计划 / Update Shiguang",
            "更新至 [ProductVersion] 会保留你的计划、专注记录、设置和开机启动选项。",
            "Update to [ProductVersion] and keep your tasks, focus history, settings and startup preference.",
            exitFirst, "Update", "Cancel");
        Button("UpdateWelcome", "Update", "更新 / Update", 1, "Cancel", "Return");
        Button("UpdateWelcome", "Cancel", "取消 / Cancel", 2, "Update", "Exit");

        Dialog("Maintenance", "管理拾光计划 / Manage Shiguang",
            "修复可恢复程序文件和快捷方式。卸载时将保留你的个人数据。",
            "Repair restores program files and shortcuts. Uninstall keeps your personal data on this PC.",
            exitFirst, "Repair", "Cancel");
        Button("Maintenance", "Repair", "修复 / Repair", 0, "Remove", "Return");
        Button("Maintenance", "Remove", "卸载 / Uninstall", 1, "Cancel", "ConfirmRemove", "NewDialog");
        Button("Maintenance", "Cancel", "取消 / Cancel", 2, "Repair", "Exit");
        Add("ControlEvent", "Maintenance", "Repair", "ReinstallMode", "omus", "1", 1);
        Add("ControlEvent", "Maintenance", "Repair", "Reinstall", "ALL", "1", 2);

        // Enter goes back by default. Only the explicit confirmation issues Remove.
        Dialog("ConfirmRemove", "卸载拾光计划 / Uninstall Shiguang",
            "确定要卸载程序并删除快捷方式吗？计划、专注记录和设置将保留在本机。",
            "Remove the app and its shortcuts? Your tasks, focus history and settings will stay on this PC.",
            "数据文件夹 / Data folder\r\n[LocalAppDataFolder]ShiguangPlanner", "Back", "Cancel");
        Button("ConfirmRemove", "Back", "返回 / Back", 0, "Remove", "Maintenance", "NewDialog");
        Button("ConfirmRemove", "Remove", "卸载 / Uninstall", 1, "Cancel", "Return");
        Button("ConfirmRemove", "Cancel", "取消 / Cancel", 2, "Back", "Exit");
        Add("ControlEvent", "ConfirmRemove", "Remove", "Remove", "ALL", "1", 1);

        Dialog("Complete", "拾光计划已就绪 / Shiguang is ready",
            "从桌面或开始菜单打开拾光计划，点击右上角的设置按钮即可切换语言。",
            "Open Shiguang from the desktop or Start menu. To switch languages, open Settings in the top right.",
            "需要接收提醒时，请保持程序运行。\r\nKeep Shiguang running to receive reminders.", "Finish", "Finish");
        Button("Complete", "Finish", "完成 / Finish", 2, "Finish", "Return");
    }

    // Present both languages in the same MSI, independent of the user's regional settings.
    static void Dialog(string id, string title, string zh, string en, string hint, string first, string cancel)
    {
        Add("Dialog", id, 50, 50, 360, 215, 7, "[ProductName]", first, first, cancel);
        Add("Control", id, "Logo", "Icon", 16, 12, 32, 32, 0x700001, null, "AppIcon", null, null);
        Add("Control", id, "Title", "Text", 58, 18, 286, 25, 3, null, @"{\HeaderFont}" + title, null, null);
        Add("Control", id, "Message", "Text", 16, 53, 328, 29, 3, null, zh, null, null);
        Add("Control", id, "English", "Text", 16, 84, 328, 39, 3, null, @"{\EnglishFont}" + en, null, null);
        Add("Control", id, "Hint", "Text", 16, 128, 328, 39, 3, null, hint, null, null);
        Add("Control", id, "Rule", "Line", 0, 171, 360, 1, 1, null, null, null, null);
    }

    static void Button(string dialog, string id, string text, int column, string next, string result,
        string action = "EndDialog")
    {
        Add("Control", dialog, id, "PushButton", 16 + 112 * column, 181, 104, 22, 3, null, text, next, null);
        Add("ControlEvent", dialog, id, action, result, "1", 3);
    }

    static void Verify()
    {
        Db = Installer.OpenDatabase(Package, 0);
        dynamic summary = Db.SummaryInformation[0];
        if (summary.Property[1] != 936 || summary.Property[15] != 10)
            throw new InvalidDataException("Invalid package metadata");
        // OpenPackage flag 1 requests a session independent of the machine's installed state.
        dynamic session = Installer.OpenPackage(Package, 1);
        if (session.Property["ProductName"] != Product || session.Property["ALLUSERS"] != "" ||
            session.Property["ProductCode"] != ProductCode || session.Property["UpgradeCode"] != UpgradeCode ||
            session.Property["ProductVersion"] != Version)
            throw new InvalidDataException("Incorrect product name or installation scope");
        if (session.DoAction("FindRelatedProducts") != 1) throw new InvalidDataException("Upgrade detection failed");
        string detected = session.Property["SG_PREVIOUS"];
        if (detected.Contains(Product100))
            Console.WriteLine("Detected the installed 1.0.0 MSI for upgrade.");
        if (detected.Contains(Product110))
            Console.WriteLine("Detected the installed 1.1.0 MSI for upgrade.");
        if (detected.Contains(Product120))
            Console.WriteLine("Detected the installed 1.2.0 MSI for upgrade.");
        if (detected.Contains(Product130))
            Console.WriteLine("Detected the installed 1.3.0 MSI for upgrade.");
        if (detected.Contains(Product160))
            Console.WriteLine("Detected the installed 1.6.0 MSI for upgrade.");
        if (detected.Contains(Product150))
            Console.WriteLine("Detected the installed 1.5.0 MSI for upgrade.");
        if (detected.Contains(Product140))
            Console.WriteLine("Detected the installed 1.4.0 MSI for upgrade.");
        session.Property["SG_PREVIOUS"] = "";
        session.Property["SG_NEWER"] = "";
        foreach (string action in new[] { "CostInitialize", "FileCost", "CostFinalize" }) {
            if (session.DoAction(action) != 1) throw new InvalidDataException(action + " failed");
        }
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Programs", "Shiguang") + Path.DirectorySeparatorChar;
        string target = session.TargetPath["INSTALLFOLDER"];
        if (!string.Equals(expected, target, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Unexpected install path " + target);
        if (session.EvaluateCondition("(&Core=3) AND NOT Installed") != 1)
            throw new InvalidDataException("Program feature is not selected");
        dynamic view = Db.OpenView("SELECT * FROM " + Quote("Shortcut"));
        view.Execute();
        int shortcuts = 0;
        for (dynamic row = view.Fetch(); row != null; row = view.Fetch()) {
            dynamic format = Installer.CreateRecord(0);
            format.StringData[0] = row.StringData[5];
            if (!string.Equals((string)session.FormatRecord(format), Path.Combine(target, App),
                StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Shortcut does not target the installed executable");
            shortcuts++;
        }
        view.Close();
        if (shortcuts != 2) throw new InvalidDataException("Missing shortcuts");
        // Check the comparison entirely in memory. No registry or install actions run here.
        if (session.EvaluateCondition(InspectStartup) != 0 || session.Property["RemovalKey"] != Marker ||
            session.DoAction("ExpectedCommand") != 1) throw new InvalidDataException("Unsafe install state");
        string command = "\"" + Path.Combine(target, App) + "\"";
        session.Property["SG_RUN_COMMAND"] = command;
        if (session.EvaluateCondition(UseRunKey) != 0) throw new InvalidDataException("Fresh install would modify Run");
        session.Property["SG_NEWER"] = "{11111111-1111-1111-1111-111111111111}";
        if (session.EvaluateCondition(SupportedVersion) != 0) throw new InvalidDataException("Downgrade allowed");
        session.Property["SG_NEWER"] = "";
        foreach (string previous in new[] { Product110, Product120, Product130, Product140, Product150, Product160,
            Product110 + ";" + Product120 + ";" + Product130 + ";" + Product140 + ";" + Product150 + ";" + Product160 }) {
            session.Property["SG_PREVIOUS"] = previous;
            if (session.EvaluateCondition(Upgrading) != 1 || session.EvaluateCondition(SupportedVersion) != 1 ||
                session.EvaluateCondition(InspectStartup) != 0 || session.EvaluateCondition(UseRunKey) != 0 ||
                session.EvaluateCondition(RestoreStartup) != 0)
                throw new InvalidDataException("Upgrade must leave the existing Run entry alone for " + previous);
        }
        session.Property["SG_PREVIOUS"] = Product110 + ";" + Product100 + ";" + Product120 + ";" + Product130 + ";" + Product140 + ";" + Product150 + ";" + Product160;
        if (session.EvaluateCondition(RestoreStartup) != 1)
            throw new InvalidDataException("1.0.0 missing from multiple product detection");
        session.Property["SG_PREVIOUS"] = Product100;
        if (session.EvaluateCondition(Upgrading) != 1 || session.EvaluateCondition(SupportedVersion) != 1)
            throw new InvalidDataException("Previous product not eligible for upgrade");
        foreach (string other in new[] { "", "\"C:\\Portable\\" + App + "\"", command + " --other" }) {
            session.Property["SG_RUN_COMMAND"] = other;
            if (session.EvaluateCondition(UseRunKey) != 0 || session.EvaluateCondition(RestoreStartup) != 0)
                throw new InvalidDataException("Unrelated startup command matched");
        }
        session.Property["SG_RUN_COMMAND"] = command;
        if (session.EvaluateCondition(RestoreStartup) != 1 || session.EvaluateCondition(UseRunKey) != 1 ||
            session.DoAction("PreserveRunCommand") != 1 || session.DoAction("ChooseRunKey") != 1 ||
            session.Property["RemovalKey"] != StartupKey || session.Property["MarkerData"] != command)
            throw new InvalidDataException("Cannot restore the installed app's startup entry");
        Console.WriteLine("Per-user installation costed for " + target);
        ExtractCabinet();
    }

    static void Check(uint status)
    {
        if (status != 0) throw new InvalidDataException("MSI API error " + status);
    }

    static void ExtractCabinet()
    {
        uint db = 0, view = 0, record = 0;
        try {
            Check(MsiOpenDatabase(Package, IntPtr.Zero, out db));
            string sql = "SELECT " + Quote("Data") + " FROM " + Quote("_Streams") + " WHERE " +
                Quote("Name") + "='" + Cab + "'";
            Check(MsiDatabaseOpenView(db, sql, out view));
            Check(MsiViewExecute(view, 0));
            Check(MsiViewFetch(view, out record));
            var bytes = new byte[32768];
            using (var output = File.Create("payload.cab")) {
                for (;;) {
                    uint length = (uint)bytes.Length;
                    Check(MsiRecordReadStream(record, 1, bytes, ref length));
                    if (length == 0) break;
                    output.Write(bytes, 0, (int)length);
                }
            }
        } finally {
            if (record != 0) MsiCloseHandle(record);
            if (view != 0) MsiCloseHandle(view);
            if (db != 0) MsiCloseHandle(db);
        }
    }

    [DllImport("msi.dll", CharSet = CharSet.Unicode)] static extern uint MsiOpenDatabase(string path, IntPtr mode, out uint db);
    [DllImport("msi.dll", CharSet = CharSet.Unicode)] static extern uint MsiDatabaseOpenView(uint db, string sql, out uint view);
    [DllImport("msi.dll")] static extern uint MsiViewExecute(uint view, uint record);
    [DllImport("msi.dll")] static extern uint MsiViewFetch(uint view, out uint record);
    [DllImport("msi.dll")] static extern uint MsiRecordReadStream(uint rec, uint index, byte[] buffer, ref uint length);
    [DllImport("msi.dll")] static extern uint MsiCloseHandle(uint handle);
}
