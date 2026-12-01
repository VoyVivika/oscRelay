using Godot;
using System;
using System.Collections.Generic;
using VoyVivika.OSCRelay.Nodes;

namespace VoyVivika.OSCRelay;

public partial class CreateNodeWindowManager : Window
{
	private Dictionary<TreeItem, Type> _types;
	
	[Export]
	public Tree Tree;
	[Export]
	public Button AddButton;
	[Export]
	public Button CancelButton;
	[Export]
	public GraphHandler Handler;
	
	
	public override void _Ready()
	{
		//TreeItem root = tree.CreateItem(index: -1);
		
		_types = new Dictionary<TreeItem, Type>();
		
		TreeItem root = Tree.CreateItem();
		root.DisableFolding = true;
		
		// OSC Nodes
		{
			TreeItem oscRoot = Tree.CreateItem(root);
			oscRoot.Collapsed = true;
			oscRoot.SetText(0, "OSC");
			oscRoot.SetSelectable(0, false);

			{
				TreeItem oscListener = Tree.CreateItem(oscRoot);
				oscListener.SetText(0, "OSC Listener");
				_types.Add(oscListener, typeof(OscListenerNode));
			}

			{
				TreeItem oscSender = Tree.CreateItem(oscRoot);
				oscSender.SetText(0, "OSC Sender");
				_types.Add(oscSender, typeof(OscSenderNode));
			}
		}
		
		// Types
		{
			TreeItem varRoot = Tree.CreateItem(root);
			varRoot.Collapsed = true;
			varRoot.SetText(0, "Types & Their Functions");
			varRoot.SetSelectable(0, false);
			
			// Integer
			{
				TreeItem varIntNode = Tree.CreateItem(varRoot);
				varIntNode.Collapsed = true;
				varIntNode.SetText(0, "Integer");
				_types.Add(varIntNode, typeof(IntegerNode));
			}
		}

		CloseRequested += OnCloseRequested;
		AddButton.Pressed += OnAddButtonPressed;
		AddButton.Disabled = true;
		CancelButton.Pressed += OnCloseRequested;
		Tree.ItemSelected += OnTreeSelectionChanged;
	}

	private void OnCloseRequested()
	{
		Hide();
	}

	private void OnTreeSelectionChanged()
	{
		AddButton.Disabled = !_types.TryGetValue(Tree.GetSelected(), out _);
	}

	private void OnAddButtonPressed()
	{
		var selection = Tree.GetSelected();
		if (selection == null) return;
		if (_types.TryGetValue(selection, out Type type))
		{
			if (type == null)
			{
				GD.PrintErr("null type gotten in create window for selection: " + nameof(selection));
				return;
			}

			BaseNode node = (BaseNode)Activator.CreateInstance(type);
			Handler.AddChild(node);
			// ReSharper disable once PossibleNullReferenceException
			node.PositionOffset = Handler.GraphClickedPosition + Handler.ScrollOffset;
			Hide();
		}
	}
	
	

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
