using Godot;
using System;

public partial class Main : Node2D
{
	// Mảng chứa danh sách các loại đồ ăn
	[Export] public Godot.Collections.Array<PackedScene> FoodScenes { get; set; }
	
	// Tốc độ tụt thanh đói (ví dụ: tụt 10 đơn vị mỗi giây)
	[Export] public float HungerDecreaseRate { get; set; } = 12.0f;

	private int _score = 0;
	private float _hungerValue = 100.0f;
	private bool _isGameOver = false;

	private Label _scoreLabel;
	private ProgressBar _hungerBar;
	private Label _gameOverLabel;
	private Timer _foodTimer;
	private AudioStreamPlayer _bgmPlayer;
	private AudioStreamPlayer _gameOverSound;
	public override void _Ready()
	{
		_scoreLabel = GetNode<Label>("ScoreLabel");
		_hungerBar = GetNode<ProgressBar>("HungerBar");
		_gameOverLabel = GetNode<Label>("GameOverLabel");
		_foodTimer = GetNode<Timer>("FoodTimer");
		_bgmPlayer = GetNode<AudioStreamPlayer>("BGMPlayer");
		_gameOverSound = GetNode<AudioStreamPlayer>("GameOverSound");
		_gameOverLabel.Visible = false; // Ẩn chữ Game Over lúc đầu
		UpdateScoreLabel();
		_hungerBar.Value = _hungerValue;
	}

	public override void _Process(double delta)
	{
		if (_isGameOver) return;

		// Giảm thanh đói theo thời gian thực
		_hungerValue -= HungerDecreaseRate * (float)delta;
		_hungerBar.Value = _hungerValue;

		// Kiểm tra điều kiện Game Over
		if (_hungerValue <= 0)
		{
			TriggerGameOver();
		}
	}

	public void OnFoodTimerTimeout()
	{
		if (_isGameOver || FoodScenes == null || FoodScenes.Count == 0) return;

		// 1. Lấy ngẫu nhiên một món ăn từ mảng FoodScenes
		RandomNumberGenerator rng = new RandomNumberGenerator();
		rng.Randomize();
		int randomIndex = rng.RandiRange(0, FoodScenes.Count - 1);
		
		Node instance = FoodScenes[randomIndex].Instantiate();
		Food foodInstance = instance as Food;

		if (foodInstance == null)
		{
			instance.QueueFree();
			return;
		}

		// 2. Tính toán vị trí rơi ngẫu nhiên trên trục X
		float screenWidth = GetViewportRect().Size.X;
		float padding = 80.0f; // Khoảng cách an toàn cách 2 bên mép màn hình
		float randomX = rng.RandfRange(padding, screenWidth - padding);
		foodInstance.Position = new Vector2(randomX, -50);

		// 3. Thêm đồ ăn vào màn hình
		AddChild(foodInstance);
	}

	public void AddScore()
	{
		if (_isGameOver) return;

		// Cộng điểm
		_score += 10;
		UpdateScoreLabel();

		// Ăn đồ ăn giúp hồi lại thanh đói (ví dụ cộng thêm 15 đơn vị)
		_hungerValue = Mathf.Clamp(_hungerValue + 15.0f, 0.0f, 100.0f);
		_hungerBar.Value = _hungerValue;
	}

	private void UpdateScoreLabel()
	{
		_scoreLabel.Text = $"Score: {_score}";
	}

	private void TriggerGameOver()
	{
		_isGameOver = true;
		_hungerValue = 0;
		_hungerBar.Value = 0;

		// Dừng đồng hồ đẻ đồ ăn
		_foodTimer.Stop();
		// 1. TẮT nhạc nền
		_bgmPlayer.Stop();
		// 2. BẬT tiếng thua cuộc
		_gameOverSound.Play();

		// Hiện chữ Game Over
	_gameOverLabel.Text = $"GAME OVER\nTong diem: {_score}\nAn phim 'M' de ve Menu";
		_gameOverLabel.Visible = true;

		// Đóng băng hoạt động của các object khác nếu cần
		GD.Print("Khủng long đã chết đói! Game Over.");
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		// Nhận diện phím M thay vì phím R
		// Xóa chữ KeyToButton(...) đi, chỉ cần để lại Key.M
if (_isGameOver && @event is InputEventKey keyEvent && keyEvent.Pressed && keyEvent.Keycode == Key.M)
		{
			// Tải lại scene Menu thay vì tải lại scene hiện tại
			GetTree().ChangeSceneToFile("res://Menu.tscn");
		}
	}
	
	// Hàm xử lý khi khủng long ăn nhầm quả bom
	public void HitBomb()
	{
		if (_isGameOver) return;

		// Trừ thanh đói (ví dụ: phạt trừ hẳn 25 đơn vị năng lượng)
		_hungerValue = Mathf.Clamp(_hungerValue - 25.0f, 0.0f, 100.0f);
		_hungerBar.Value = _hungerValue;

		GD.Print("Chao ôi! Ăn nhầm bom rồi, bị trừ thanh đói!");

		// Kiểm tra nếu trúng bom mà thanh đói tụt về 0 thì Game Over luôn
		if (_hungerValue <= 0)
		{
			TriggerGameOver();
		}
	}
}
