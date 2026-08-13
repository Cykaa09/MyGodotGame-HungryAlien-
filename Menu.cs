using Godot;
using System;

public partial class Menu : Control
{
	// Hàm này sẽ chạy khi bấm vào nút Màn 1
	public void OnLevel1ButtonPressed()
	{
		// Chuyển sang màn hình Main (Màn 1)
		GetTree().ChangeSceneToFile("res://main.tscn");
	}

	// Hàm này sẽ chạy khi bấm vào nút Màn 2
	public void OnLevel2ButtonPressed()
	{
		// Chuyển sang màn hình Level 2
		GetTree().ChangeSceneToFile("res://Level2.tscn");
	}
}
