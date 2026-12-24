using Godot;
using System;

[Tool]
public partial class TileToolUI : Control
{
	public TileTool tileTool;
	private Button initButton;
	private CheckButton enableToolButton;
	private Label statusLabel;
	private Button clearGridButton;
	private Button saveSceneButton;
	private HSlider gridScaleSlider;
	private HSlider tileScaleSlider;
	private Label gridScaleValue;
	private Label tileScaleValue;
	private Button browseButton;
	private Label folderPathLabel;
	private EditorFileDialog folderDialog;
	private EditorFileDialog saveDialog;

	public override void _EnterTree()
	{
		initButton = GetNode<Button>("MarginContainer/VBoxContainer/Init");
		enableToolButton = GetNode<CheckButton>("MarginContainer/VBoxContainer/ToolStateSection/EnableToolButton");
		statusLabel = GetNode<Label>("MarginContainer/VBoxContainer/Header/StatusLabel");
		browseButton = GetNode<Button>("MarginContainer/VBoxContainer/FolderSelection/BrowseButton");
		folderPathLabel = GetNode<Label>("MarginContainer/VBoxContainer/FolderSelection/FolderPath");

		gridScaleSlider = FindChild("GridScaleSlider", true, false) as HSlider;
		tileScaleSlider = FindChild("TileScaleSlider", true, false) as HSlider;
		gridScaleValue = FindChild("GridScaleValue", true, false) as Label;
		tileScaleValue = FindChild("TileScaleValue", true, false) as Label;
		clearGridButton = FindChild("ClearGridButton", true, false) as Button;
		saveSceneButton = FindChild("SaveSceneButton", true, false) as Button;

		initButton.Pressed += Init;
		enableToolButton.Toggled += SetToolActive;
		browseButton.Pressed += BrowseForFolder;
		clearGridButton.Pressed += ClearGrid;
		saveSceneButton.Pressed += SaveScene;
		gridScaleSlider.ValueChanged += OnGridScaleChanged;
		tileScaleSlider.ValueChanged += OnTileScaleChanged;
	}

	public override void _Ready()
	{
		gridScaleSlider.Value = tileTool.gridScale;
		tileScaleSlider.Value = tileTool.tileScale;
		gridScaleValue.Text = tileTool.gridScale.ToString("0.0");
		tileScaleValue.Text = tileTool.tileScale.ToString("0.0");

		folderDialog = new EditorFileDialog();
		folderDialog.Title = "Select Tile Set Folder";
		folderDialog.FileMode = FileDialog.FileModeEnum.OpenDir;
		folderDialog.Access = FileDialog.AccessEnum.Resources;

		saveDialog = new EditorFileDialog();
		saveDialog.Title = "Save Tile Scene";
		saveDialog.FileMode = FileDialog.FileModeEnum.SaveFile;
		saveDialog.Access = FileDialog.AccessEnum.Resources;
		saveDialog.AddFilter("*.tscn", "Godot Scene");

		EditorInterface.Singleton.GetBaseControl().AddChild(folderDialog);
		EditorInterface.Singleton.GetBaseControl().AddChild(saveDialog);

		folderDialog.DirSelected += OnFolderSelected;
		saveDialog.FileSelected += OnSaveFileSelected;

		string startPath = tileTool.tileFolderPath;

		if (!startPath.StartsWith("res://"))
		{
			startPath = "res://" + startPath.TrimStart('/');
		}

		folderDialog.CurrentDir = startPath.TrimEnd('/');

		folderPathLabel.Text = tileTool.tileFolderPath;
	}

	public void Init()
	{
		if (tileTool == null)
		{
			GD.PushError("TileTool reference is missing from the UI.");
			return;
		}

		tileTool.Init();
		enableToolButton.SetPressedNoSignal(true);
		statusLabel.Text = "Enabled";
	}

	private void SetToolActive(bool enabled)
	{
		if (tileTool == null)
		{
			GD.PushError("TileTool reference is missing.");
			return;
		}

		tileTool.toolActive = enabled;
		statusLabel.Text = enabled ? "Enabled" : "Disabled";
	}

	private void OnGridScaleChanged(double value)
	{
		tileTool.SetGridScale((float)value);
		gridScaleValue.Text = value.ToString("0.0");
	}

	private void OnTileScaleChanged(double value)
	{
		tileTool.SetTileScale((float)value);
		tileScaleValue.Text = value.ToString("0.0");
	}

	private void BrowseForFolder()
	{
		folderDialog.PopupFileDialog();
	}

	private void OnFolderSelected(string path)
	{
		if (tileTool == null)
		{
			GD.PushError("TileTool reference is missing.");
			return;
		}

		if (!path.EndsWith("/"))
		{
			path += "/";
		}

		tileTool.tileFolderPath = path;
		folderPathLabel.Text = path;
	}

	private void SaveScene()
	{
		if (tileTool == null)
		{
			GD.PushError("TileTool reference is missing.");
			return;
		}

		saveDialog.PopupFileDialog();
	}

	private void OnSaveFileSelected(string path)
	{
		tileTool.SaveTileScene(path);
	}

	private void ClearGrid()
	{
		if (tileTool == null)
		{
			GD.PushError("TileTool reference is missing.");
			return;
		}

		tileTool.DiscardTiles();
	}

	public override void _ExitTree()
	{
		if (folderDialog != null)
		{
			folderDialog.QueueFree();
		}

		if (saveDialog != null)
		{
			saveDialog.QueueFree();
		}
	}
}