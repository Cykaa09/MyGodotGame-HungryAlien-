using Godot;
using System;

public partial class Player : Area2D
{
	[Export] public int Speed { get; set; } = 500; // Tốc độ di chuyển
	
	
	private AnimatedSprite2D _animatedSprite2D;
	private CollisionShape2D _collisionShape;
	private AudioStreamPlayer _eatSound;
	public override void _Ready()
	{
		
		_animatedSprite2D = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		_collisionShape = GetNode<CollisionShape2D>("CollisionShape2D");
		
		_animatedSprite2D.Play("idle");
		_eatSound = GetNode<AudioStreamPlayer>("EatSound");
	}

	public override void _Process(double delta)
	{
		var velocity = Vector2.Zero;

		// Xử lý Input di chuyển trái phải
		if (Input.IsActionPressed("ui_right")) velocity.X += 1;
		if (Input.IsActionPressed("ui_left")) velocity.X -= 1;

		if (velocity.Length() > 0)
		{
			velocity = velocity.Normalized() * Speed;
			_animatedSprite2D.Play("run");
			
			// Xử lý lật hình ảnh nhân vật
			bool isMovingLeft = velocity.X < 0;
			_animatedSprite2D.FlipH = isMovingLeft;
			
			// Lật luôn cả vị trí của hitbox (cái miệng) để đồng bộ với hướng quay đầu của Sprite
			float currentHitboxY = _collisionShape.Position.Y;
			float absoluteHitboxX = Mathf.Abs(_collisionShape.Position.X);
			_collisionShape.Position = new Vector2(isMovingLeft ? -absoluteHitboxX : absoluteHitboxX, currentHitboxY);
			
			
		}
		else
		{
			_animatedSprite2D.Play("idle");
		}

		/// 1. Cập nhật vị trí nhân vật
		Position += velocity * (float)delta;

		// 2. Lấy chiều rộng thực tế của màn hình (viền tím)
		float screenWidth = GetViewportRect().Size.X;

		// 3. Tạo một khoảng đệm để đuôi hoặc đầu khủng long không bị lọt ra ngoài mép
		float padding = 40.0f; // Bạn có thể tăng giảm số này cho vừa mắt

		// 4. Ép toạ độ X nằm gọn bên trong màn hình
		Position = new Vector2(
			Mathf.Clamp(Position.X, padding, screenWidth - padding),
			Position.Y
		);
	}

	// Hàm va chạm giờ đã nằm an toàn BÊN TRONG class Player
	public void OnAreaEntered(Area2D area)
	{
		// Kiểm tra xem vật chạm vào có phải nhóm "foods" không
		if (area.IsInGroup("foods"))
		{
			=area.QueueFree(); // Xóa vật phẩm khỏi màn hình (ăn mất)
			_eatSound.Play();
			// Gọi hàm AddScore từ Main
			Node mainScene = GetTree().Root.GetNode("Main");
			if (mainScene is Main mainScript)
			{
				mainScript.AddScore();
			}
		}
		else if (area.IsInGroup("bombs"))
		{
			area.QueueFree(); // Xóa quả bom đi ngay lập tức
			
			// Bạn có thể phát tiếng nổ, tạm thời dùng chung tiếng ăn hoặc để im tùy ý
			_eatSound.Play(); 
			
			Node mainScene = GetTree().Root.GetNode("Main");
			if (mainScene is Main mainScript)
			{
				mainScript.HitBomb(); // Gọi hàm xử lý trúng bom bên Main
			}
		}
	}
}
