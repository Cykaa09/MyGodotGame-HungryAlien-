using Godot;
using System;

public partial class Food : Area2D
{
	[Export] public float FallSpeed { get; set; } = 250.0f; // Tốc độ rơi, có thể chỉnh trong Inspector

	public override void _Process(double delta)
	{
		// Rơi thẳng xuống (cộng thêm vào trục Y)
		Position += new Vector2(0, FallSpeed * (float)delta);

		// Nếu rơi quá mép dưới màn hình (ví dụ: tọa độ Y vượt quá chiều cao màn hình + một khoảng đệm)
		if (Position.Y > GetViewportRect().Size.Y + 50)
		{
			QueueFree(); // Xóa object này khỏi bộ nhớ
		}
	}
}
