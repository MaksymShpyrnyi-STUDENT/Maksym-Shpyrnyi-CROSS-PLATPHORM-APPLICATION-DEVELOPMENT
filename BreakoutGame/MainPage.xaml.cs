using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.Maui.Controls;
using Plugin.Maui.Audio;
namespace BreakoutGame;

// ============================================================
// NAME: Maksym Shpyrnyi
// STUDENT ID: G00484144
// PROJECT: BREAKOUT GAME
// FILE: MainPage.xaml.cs
// FRAMEWORK: .NET MAUI 10.0
// ============================================================
//
// DESCRIPTION:
//
// This file contains the main programming logic for the Breakout arcade game.
//
// The game is developed using C# and .NET MAUI.
//
// The player controls a paddle at the bottom of the screen and uses it to bounce a moving ball towards bricks.
//
// The main objective is to destroy all bricks without allowing the ball to fall below the paddle.
//
// The application includes:
//
// 1. Ball movement and collision detection.
// 2. Paddle movement using touch and buttons.
// 3. Normal bricks and strong bricks.
// 4. Three levels with increasing difficulty.
// 5. A scoring system.
// 6. A limited number of lives.
// 7. Start, pause, resume and game-over states.
// 8. Two additional gameplay features.
// 9. Customisable game settings.
// 10. JSON saving and loading.
// 11. Custom paddle images using FilePicker.
// 12. Responsive game positioning.
//
// The graphical interface is defined in MainPage.xaml.
//
// ============================================================


// ============================================================
// CLASS 1: GAME STATE
// ============================================================

/// <summary>
/// Defines the different states that the game can enter.
///
/// An enumeration is used because the game should only be in one state at a time.
///
/// Menu:
/// The game has not started and the start menu is displayed.
///
/// Playing:
/// The game is active and the ball moves continuously.
///
/// Paused:
/// The game is temporarily stopped.
///
/// GameOver:
/// The player has lost all remaining lives.
///
/// LevelComplete:
/// The player has destroyed all bricks in the current level.
///
/// Won:
/// The player has successfully completed all three levels.
///
/// Using an enum makes the program easier to understand and prevents invalid combinations of game states.
/// </summary>
public enum GameState
{
    Menu,
    Playing,
    Paused,
    GameOver,
    LevelComplete,
    Won
}


// ============================================================
// CLASS 2: BRICK
// ============================================================

/// <summary>
/// Represents an individual brick in the Breakout game.
///
/// Each brick has:
///
/// Bounds:
/// The position and dimensions of the brick.
///
/// Health:
/// The number of hits required to destroy the brick.
///
/// Colour:
/// The colour used when drawing the brick.
///
/// Normal bricks have one health point.
///
/// Strong bricks have two health points and must
/// be hit twice before they are destroyed.
/// </summary>
public class Brick
{
    /// <summary>
    /// Stores the brick's position, width and height.
    ///
    /// RectF represents a rectangle using floating-point
    /// coordinates.
    /// </summary>
    public RectF Bounds { get; set; }

    /// <summary>
    /// Stores the number of hits remaining before
    /// the brick is destroyed.
    /// </summary>
    public int Health { get; set; }

    /// <summary>
    /// Stores the colour of the brick.
    ///
    /// Blue is used as the default colour.
    /// </summary>
    public Color Colour { get; set; } = Colors.Blue;
}


// ============================================================
// CLASS 3: GAME SAVE DATA
// ============================================================

/// <summary>
/// Stores the information that must be saved between
/// application sessions.
///
/// This class is converted into JSON using
/// System.Text.Json.
///
/// The saved information includes:
///
/// - Highest score.
/// - Highest unlocked level.
/// - Best score for each level.
/// - Selected difficulty.
/// - Selected paddle colour.
/// - Selected theme.
/// - Custom paddle image location.
///
/// Saving these values allows the application to restore
/// the player's progress and settings after restarting.
/// </summary>
public class GameSaveData
{
    /// <summary>
    /// Stores the highest score achieved by the player.
    /// </summary>
    public int HighestScore { get; set; }

    /// <summary>
    /// Stores the highest level unlocked.
    ///
    /// Level one is available by default.
    /// </summary>
    public int UnlockedLevel { get; set; } = 1;

    /// <summary>
    /// Stores the best score achieved for each level.
    ///
    /// The dictionary key represents the level number.
    ///
    /// The dictionary value represents the best score.
    /// </summary>
    public Dictionary<int, int> BestLevelScores { get; set; } = new();

    /// <summary>
    /// Stores the selected difficulty.
    ///
    /// 0 = Easy
    /// 1 = Normal
    /// 2 = Hard
    /// </summary>
    public int Difficulty { get; set; } = 1;

    /// <summary>
    /// Stores the selected paddle colour.
    ///
    /// 0 = Blue
    /// 1 = Green
    /// 2 = Orange
    /// </summary>
    public int PaddleColour { get; set; }

    /// <summary>
    /// Determines whether the dark theme is enabled.
    /// </summary>
    public bool DarkTheme { get; set; } = true;

    /// <summary>
    /// Stores the local path of the selected paddle image.
    ///
    /// An empty string means no custom image is selected.
    /// </summary>
    public string PaddleImagePath { get; set; } = "";
    /// <summary>
    /// Stores whether sound effects are enabled.
    /// </summary>
    public bool SoundEnabled { get; set; } = true;

    /// <summary>
    /// Stores whether background music is enabled.
    /// </summary>
    public bool MusicEnabled { get; set; } = true;
}


// ============================================================
// CLASS 4: BREAKOUT DRAWABLE
// ============================================================

/// <summary>
/// Draws the graphical objects used in the Breakout game.
///
/// The class implements the IDrawable interface.
///
/// IDrawable provides the Draw() method, which allows
/// custom graphics to be displayed inside GraphicsView.
///
/// This class draws:
///
/// 1. The game background.
/// 2. The bricks.
/// 3. The paddle.
/// 4. The ball.
///
/// The positions of these objects are calculated
/// by the MainPage class.
///
/// GraphicsView is then refreshed using Invalidate().
/// </summary>
public class BreakoutDrawable : IDrawable
{
    /// <summary>
    /// Contains all bricks currently in the game.
    /// </summary>
    public List<Brick> Bricks { get; set; } = new();

    // BALL PROPERTIES

    /// <summary>
    /// Horizontal position of the ball.
    /// </summary>
    public float BallX { get; set; }

    /// <summary>
    /// Vertical position of the ball.
    /// </summary>
    public float BallY { get; set; }

    /// <summary>
    /// Radius of the ball in drawing units.
    /// </summary>
    public float BallRadius { get; set; } = 8;

    // PADDLE PROPERTIES

    /// <summary>
    /// Horizontal position of the paddle.
    /// </summary>
    public float PaddleX { get; set; }

    /// <summary>
    /// Vertical position of the paddle.
    /// </summary>
    public float PaddleY { get; set; }

    /// <summary>
    /// Current width of the paddle.
    /// </summary>
    public float PaddleWidth { get; set; } = 90;

    /// <summary>
    /// Height of the paddle.
    /// </summary>
    public float PaddleHeight { get; set; } = 15;

    // APPEARANCE PROPERTIES

    /// <summary>
    /// Determines whether the dark theme is enabled.
    /// </summary>
    public bool DarkTheme { get; set; } = true;

    /// <summary>
    /// Determines whether a custom paddle image is used.
    ///
    /// When true, the normal coloured paddle is not drawn.
    /// </summary>
    public bool UseCustomPaddle { get; set; }

    /// <summary>
    /// Colour used when drawing the normal paddle.
    /// </summary>
    public Color PaddleColour { get; set; } = Colors.DeepSkyBlue;

    // ========================================================
    // DRAW METHOD
    // ========================================================

    /// <summary>
    /// Draws the game objects onto the GraphicsView canvas.
    ///
    /// The method receives:
    ///
    /// canvas:
    /// The drawing surface used to display graphics.
    ///
    /// dirtyRect:
    /// The rectangular area that needs to be redrawn.
    ///
    /// The method draws the background first,
    /// followed by the bricks, paddle and ball.
    ///
    /// Drawing objects in this order ensures that
    /// the ball appears above the background and bricks.
    /// </summary>
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        // ----------------------------------------------------
        // STEP 1: DRAW THE BACKGROUND
        // ----------------------------------------------------

        // Select the background colour based on the theme.
        canvas.FillColor = DarkTheme
            ? Color.FromArgb("#101827")
            : Color.FromArgb("#E2E8F0");

        // Fill the entire drawing area.
        canvas.FillRectangle(dirtyRect);

        // ----------------------------------------------------
        // STEP 2: DRAW THE BRICKS
        // ----------------------------------------------------

        // Loop through every brick that has not been destroyed.
        foreach (Brick brick in Bricks)
        {
            // Select the colour of the current brick.
            canvas.FillColor = brick.Colour;

            // Draw the brick as a rounded rectangle.
            canvas.FillRoundedRectangle(
                brick.Bounds.X,
                brick.Bounds.Y,
                brick.Bounds.Width,
                brick.Bounds.Height,
                4);

            // Strong bricks have more than one health point.
            if (brick.Health > 1)
            {
                // Draw a white marker in the centre.
                canvas.FillColor = Colors.White;

                canvas.FillCircle(
                    brick.Bounds.Center.X,
                    brick.Bounds.Center.Y,
                    4);
            }
        }

        // ----------------------------------------------------
        // STEP 3: DRAW THE PADDLE
        // ----------------------------------------------------

        // Only draw the standard paddle when the player
        // has not selected a custom image.
        if (!UseCustomPaddle)
        {
            // Apply the selected paddle colour.
            canvas.FillColor = PaddleColour;

            // Draw the paddle as a rounded rectangle.
            canvas.FillRoundedRectangle(
                PaddleX,
                PaddleY,
                PaddleWidth,
                PaddleHeight,
                7);
        }

        // ----------------------------------------------------
        // STEP 4: DRAW THE BALL
        // ----------------------------------------------------

        // Select white as the ball colour.
        canvas.FillColor = Colors.White;

        // Draw the ball as a circle.
        canvas.FillCircle(
            BallX,
            BallY,
            BallRadius);
    }
}


// ============================================================
// CLASS 5: MAIN PAGE
// ============================================================

/// <summary>
/// MainPage controls the Breakout game's behaviour.
///
/// This class connects the graphical interface
/// with the game logic.
///
/// Responsibilities include:
///
/// - Starting and restarting the game.
/// - Creating levels.
/// - Moving the ball.
/// - Detecting collisions.
/// - Moving the paddle.
/// - Managing lives and scores.
/// - Activating power-ups.
/// - Pausing and resuming.
/// - Saving and loading progress.
/// - Managing settings.
/// - Loading custom images.
/// - Updating the interface.
/// </summary>
public partial class MainPage : ContentPage
{

    // ========================================================
    // SECTION 1: GAME CONSTANTS
    // ========================================================

    /// <summary>
    /// Maximum number of levels available in the game.
    ///
    /// The assignment requires at least three levels.
    /// </summary>
    private const int MaximumLevel = 3;

    /// <summary>
    /// Radius of the ball.
    ///
    /// This value is also used during collision detection.
    /// </summary>
    private const float BallRadius = 8;

    /// <summary>
    /// Height of the paddle.
    /// </summary>
    private const float PaddleHeight = 15;

    /// <summary>
    /// Normal width of the paddle.
    ///
    /// Power-ups can temporarily increase this value.
    /// </summary>
    private const float BasePaddleWidth = 90;

    /// <summary>
    /// Distance moved when a paddle movement button
    /// is pressed once.
    /// </summary>
    private const float PaddleSpeed = 28;

    // ========================================================
    // SECTION 2: GAME OBJECTS
    // ========================================================

    /// <summary>
    /// Drawable object responsible for displaying
    /// the ball, paddle, bricks and background.
    /// </summary>
    private readonly BreakoutDrawable drawable = new();

    /// <summary>
    /// Collection containing all remaining bricks.
    ///
    /// Bricks are removed when their health reaches zero.
    /// </summary>
    private readonly List<Brick> bricks = new();

    // ========================================================
    // SECTION 3: GAME STATE VARIABLES
    // ========================================================

    /// <summary>
    /// Stores the current game state.
    ///
    /// The game begins in the Menu state.
    /// </summary>
    private GameState gameState = GameState.Menu;

    /// <summary>
    /// Stores the player's current score.
    /// </summary>
    private int score;

    /// <summary>
    /// Stores the number of remaining lives.
    ///
    /// The player begins with three lives.
    /// </summary>
    private int lives = 3;

    /// <summary>
    /// Stores the current level number.
    /// </summary>
    private int level = 1;

    /// <summary>
    /// Counts the number of bricks destroyed
    /// during the current level.
    ///
    /// This value is used to activate power-ups.
    /// </summary>
    private int destroyedBricks;

    // ========================================================
    // SECTION 4: BALL MOVEMENT VARIABLES
    // ========================================================

    /// <summary>
    /// Current horizontal position of the ball.
    /// </summary>
    private float ballX;

    /// <summary>
    /// Current vertical position of the ball.
    /// </summary>
    private float ballY;

    /// <summary>
    /// Horizontal velocity of the ball.
    ///
    /// Positive values move the ball right.
    /// Negative values move the ball left.
    /// </summary>
    private float velocityX = 3;

    /// <summary>
    /// Vertical velocity of the ball.
    ///
    /// Positive values move the ball down.
    /// Negative values move the ball up.
    /// </summary>
    private float velocityY = -4;

    // ========================================================
    // SECTION 5: PADDLE VARIABLES
    // ========================================================

    /// <summary>
    /// Horizontal position of the paddle.
    /// </summary>
    private float paddleX;

    /// <summary>
    /// Vertical position of the paddle.
    /// </summary>
    private float paddleY;

    /// <summary>
    /// Current width of the paddle.
    ///
    /// This value increases when the wide-paddle
    /// power-up is activated.
    /// </summary>
    private float paddleWidth = BasePaddleWidth;

    // ========================================================
    // SECTION 6: GAME AREA DIMENSIONS
    // ========================================================

    /// <summary>
    /// Width of the available playing area.
    /// </summary>
    private float gameWidth;

    /// <summary>
    /// Height of the available playing area.
    /// </summary>
    private float gameHeight;

    // ========================================================
    // SECTION 7: POWER-UP VARIABLES
    // ========================================================

    /// <summary>
    /// Indicates whether the wide-paddle power-up
    /// has already been activated during this level.
    /// </summary>
    private bool widePaddleActivated;

    /// <summary>
    /// Indicates whether the extra-life power-up
    /// has already been activated during this level.
    /// </summary>
    private bool extraLifeActivated;

    /// <summary>
    /// Number of timer updates remaining before
    /// the wide-paddle power-up expires.
    /// </summary>
    private int widePaddleTicks;

    // ========================================================
    // SECTION 8: SAVE DATA
    // ========================================================

    /// <summary>
    /// Stores the player's saved progress and settings.
    /// </summary>
    private GameSaveData saveData = new();

    /// <summary>
    /// Full path of the JSON save file.
    ///
    /// FileSystem.AppDataDirectory provides a suitable
    /// application-specific storage location.
    ///
    /// The file is named breakout_save.json.
    /// </summary>
    private readonly string saveFilePath =
        Path.Combine(
            FileSystem.AppDataDirectory,
            "breakout_save.json");

    /// <summary>
    /// Prevents multiple save operations from writing
    /// to the same file simultaneously.
    /// </summary>
    private readonly SemaphoreSlim saveLock = new(1, 1);

    /// <summary>
    /// Prevents settings events from saving incomplete
    /// values while settings are being restored.
    /// </summary>
    private bool loadingSettings;

    // ========================================================
    // SECTION 9: GAME TIMER
    // ========================================================

    /// <summary>
    /// Timer responsible for updating the game.
    ///
    /// The timer runs approximately every 16 milliseconds.
    ///
    /// This corresponds to approximately 60 updates
    /// per second.
    /// </summary>
    
    private readonly IDispatcherTimer gameTimer;

    // ========================================================
    // SECTION 10: CONSTRUCTOR
    // ========================================================

    /// <summary>
    /// Initialises the MainPage and prepares the game.
    ///
    /// The constructor:
    ///
    /// 1. Loads the XAML interface.
    /// 2. Connects the drawable object.
    /// 3. Creates the game timer.
    /// 4. Sets default settings.
    /// 5. Registers page lifecycle events.
    /// 6. Displays the main menu.
    /// </summary>
    public MainPage()
    {
        // Load all controls defined in MainPage.xaml.
        InitializeComponent();

        // Connect the brick collection to the drawable.
        drawable.Bricks = bricks;

        // Assign the drawable to GraphicsView.
        GameView.Drawable = drawable;

        // Create the game timer.
        gameTimer = Dispatcher.CreateTimer();

        // Set the timer interval to approximately 60 FPS.
        gameTimer.Interval = TimeSpan.FromMilliseconds(16);

        // Register the method called on each timer update.
        gameTimer.Tick += GameTimer_Tick;

        // Select Normal difficulty by default.
        DifficultyPicker.SelectedIndex = 1;

        // Select Blue paddle colour by default.
        ColourPicker.SelectedIndex = 0;

        // Register the page loading event.
        Loaded += MainPage_Loaded;

        // Register the page unloading event.
        Unloaded += MainPage_Unloaded;

        // Display the initial menu.
        ShowMenu("BREAKOUT", "Destroy all bricks!");
        
    }
    // ========================================================
    // SECTION 11: PAGE LIFECYCLE
    // ========================================================

    /// <summary>
    /// Runs when the page is loaded.
    ///
    /// This method:
    ///
    /// 1. Loads saved data from JSON.
    /// 2. Restores the player's settings.
    /// 3. Resets the initial ball and paddle positions.
    /// 4. Updates the scoreboard.
    /// 5. Refreshes the game graphics.
    /// </summary>
    private async void MainPage_Loaded(
        object? sender,
        EventArgs e)
    {
        await LoadAudioAsync();
        // Load previously saved progress.
        await LoadGameAsync();

        // Restore saved settings.
        ApplySettings();

        // Set the initial ball and paddle positions.
        ResetBallAndPaddle();

        // Update score, level and lives labels.
        UpdateDisplay();

        // Request a redraw of the game area.
        GameView.Invalidate();
    }

    /// <summary>
    /// Runs when the page is unloaded.
    ///
    /// The timer is stopped to avoid unnecessary
    /// processing after leaving the page.
    ///
    /// The current score and settings are saved.
    /// </summary>
    private async void MainPage_Unloaded(
        object? sender,
        EventArgs e)
    {
        // Stop the game timer.
        gameTimer.Stop();

        // Save the current progress.
        await SaveGameAsync();
    }

    // ========================================================
    // SECTION 12: STARTING THE GAME
    // ========================================================

    /// <summary>
    /// Starts a completely new game.
    ///
    /// The score is reset to zero.
    ///
    /// The player receives three lives.
    ///
    /// The game begins at level one.
    ///
    /// Previously saved high scores and settings
    /// are not deleted.
    /// </summary>
    private void StartGame()
    {
        // Reset the current score.
        score = 0;

        // Give the player three lives.
        lives = 3;

        // Start from the first level.
        level = 1;

        // Initialise the first level.
        StartLevel();
    }

    // ========================================================
    // SECTION 13: STARTING A LEVEL
    // ========================================================

    /// <summary>
    /// Prepares and starts the current level.
    ///
    /// The method:
    ///
    /// 1. Resets the number of destroyed bricks.
    /// 2. Resets power-up states.
    /// 3. Restores the normal paddle width.
    /// 4. Creates the bricks.
    /// 5. Resets the ball and paddle.
    /// 6. Changes the game state to Playing.
    /// 7. Hides the menu.
    /// 8. Starts the timer.
    /// </summary>
    private void StartLevel()
    {
        StartBackgroundMusic();
        // Reset the number of destroyed bricks.
        destroyedBricks = 0;

        // Allow the wide-paddle power-up to activate again.
        widePaddleActivated = false;

        // Allow the extra-life power-up to activate again.
        extraLifeActivated = false;

        // Reset the power-up duration.
        widePaddleTicks = 0;

        // Restore the normal paddle width.
        paddleWidth = BasePaddleWidth;

        // Generate the brick layout.
        CreateBricks();

        // Reset the ball and paddle positions.
        ResetBallAndPaddle();

        // Set the game to the Playing state.
        gameState = GameState.Playing;

        // Hide the start menu.
        MenuPanel.IsVisible = false;

        // Hide the settings panel.
        SettingsPanel.IsVisible = false;

        // Reset the pause button text.
        PauseButton.Text = "PAUSE";

        // Display an instruction to the player.
        StatusLabel.Text = "Break all the bricks!";

        // Refresh the scoreboard.
        UpdateDisplay();

        // Start the game loop.
        gameTimer.Start();
    }

    // ========================================================
    // SECTION 14: CREATING BRICKS
    // ========================================================

    /// <summary>
    /// Creates the bricks for the current level.
    ///
    /// The game uses seven columns of bricks.
    ///
    /// The number of rows increases with each level:
    ///
    /// Level 1: Four rows.
    /// Level 2: Five rows.
    /// Level 3: Six rows.
    ///
    /// Starting from level two, some bricks require
    /// two hits before they can be destroyed.
    ///
    /// The brick width is calculated using the
    /// available game area width.
    ///
    /// This helps the layout adapt to different
    /// screen sizes.
    /// </summary>
    private void CreateBricks()
    {
        // Remove bricks from the previous level.
        bricks.Clear();

        // Do not create bricks until the game area
        // has a valid width.
        if (gameWidth <= 0)
            return;

        // Increase the number of rows for later levels.
        int rows = 3 + level;

        // Use seven columns.
        int columns = 7;

        // Space between neighbouring bricks.
        float spacing = 5;

        // Horizontal margin around the brick layout.
        float margin = 10;

        // Calculate the width of each brick.
        float brickWidth =
            (gameWidth - margin * 2 - spacing * (columns - 1))
            / columns;

        // Set the height of each brick.
        float brickHeight = 22;

        // Loop through each row.
        for (int row = 0; row < rows; row++)
        {
            // Loop through each column.
            for (int column = 0; column < columns; column++)
            {
                // Determine whether this brick is strong.
                //
                // Strong bricks appear from level two.
                //
                // The modulo operator (%) is used
                // to distribute strong bricks across
                // the brick layout.
                bool strongBrick =
                    level >= 2 && (row + column) % 3 == 0;

                // Create a new brick object.
                Brick brick = new()
                {
                    // Calculate the brick's position.
                    Bounds = new RectF(
                        margin + column * (brickWidth + spacing),
                        45 + row * (brickHeight + spacing),
                        brickWidth,
                        brickHeight),

                    // Strong bricks require two hits.
                    // Normal bricks require one hit.
                    Health = strongBrick ? 2 : 1,

                    // Use different colours to distinguish
                    // strong bricks from normal bricks.
                    Colour = strongBrick
                        ? Colors.OrangeRed
                        : row % 2 == 0
                            ? Colors.DodgerBlue
                            : Colors.MediumPurple
                };

                // Add the brick to the collection.
                bricks.Add(brick);
            }
        }
    }

    // ========================================================
    // SECTION 15: RESETTING THE BALL AND PADDLE
    // ========================================================

    /// <summary>
    /// Places the ball and paddle at their starting positions.
    ///
    /// The paddle is placed near the bottom of the game area.
    ///
    /// The ball is placed above the paddle.
    ///
    /// The initial velocity is calculated using the
    /// selected difficulty and current level.
    ///
    /// This method is called when:
    ///
    /// - A level begins.
    /// - The player loses a life.
    /// - The initial layout becomes available.
    /// </summary>
    private void ResetBallAndPaddle()
    {
        // Ensure the game area has valid dimensions.
        if (gameWidth <= 0 || gameHeight <= 0)
            return;

        // Restore the normal paddle width unless
        // the wide-paddle power-up is still active.
        if (widePaddleTicks <= 0)
        {
            paddleWidth = BasePaddleWidth;
        }

        // Centre the paddle horizontally.
        paddleX = (gameWidth - paddleWidth) / 2;

        // Position the paddle near the bottom.
        paddleY = gameHeight - 35;

        // Centre the ball horizontally.
        ballX = gameWidth / 2;

        // Position the ball above the paddle.
        ballY = paddleY - 25;

        // Calculate the current ball speed.
        float speed = GetBallSpeed();

        // Give the ball horizontal movement.
        velocityX = speed * 0.6f;

        // Give the ball upward vertical movement.
        velocityY = -speed * 0.8f;

        // Update the graphical representation.
        UpdateDrawable();
    }

    // ========================================================
    // SECTION 16: CALCULATING BALL SPEED
    // ========================================================

    /// <summary>
    /// Calculates the speed of the ball.
    ///
    /// The speed depends on:
    ///
    /// 1. The selected difficulty.
    /// 2. The current level.
    ///
    /// Easy difficulty produces slower movement.
    ///
    /// Hard difficulty produces faster movement.
    ///
    /// Later levels also increase the speed.
    ///
    /// This creates increasing gameplay difficulty.
    /// </summary>
    /// <returns>
    /// The calculated ball speed.
    /// </returns>
    private float GetBallSpeed()
    {
        // Read the selected difficulty.
        int difficulty = Math.Max(
            0,
            DifficultyPicker.SelectedIndex);

        // Calculate speed based on difficulty and level.
        return 4.5f
            + difficulty * 1.1f
            + (level - 1) * 0.7f;
    }

    // ========================================================
    // SECTION 17: MAIN GAME LOOP
    // ========================================================

    /// <summary>
    /// Executes whenever the game timer ticks.
    ///
    /// The timer runs approximately every 16 milliseconds.
    ///
    /// This creates continuous animation.
    ///
    /// During each update:
    ///
    /// 1. The ball position is updated.
    /// 2. Collisions are checked.
    /// 3. Power-up durations are updated.
    /// 4. Drawable positions are refreshed.
    /// 5. GraphicsView is redrawn.
    ///
    /// The method only updates gameplay when
    /// the game state is Playing.
    /// </summary>
    private void GameTimer_Tick(
        object? sender,
        EventArgs e)
    {
        // Do not update gameplay while paused,
        // in the menu, or after the game ends.
        if (gameState != GameState.Playing)
            return;

        // Move the ball and detect collisions.
        UpdateBall();

        // A collision may have ended the game
        // or completed the current level.
        if (gameState != GameState.Playing)
            return;

        // Update active power-up durations.
        UpdatePowerUps();

        // Copy positions into the drawable.
        UpdateDrawable();

        // Redraw the game.
        GameView.Invalidate();
    }

    // ========================================================
    // SECTION 18: BALL MOVEMENT AND COLLISIONS
    // ========================================================

    /// <summary>
    /// Updates the ball position and handles collisions.
    ///
    /// This is one of the most important methods
    /// in the Breakout game.
    ///
    /// The method checks collisions with:
    ///
    /// - The left wall.
    /// - The right wall.
    /// - The top wall.
    /// - The paddle.
    /// - The bricks.
    ///
    /// The ball moves using two velocity values:
    ///
    /// velocityX controls horizontal movement.
    /// velocityY controls vertical movement.
    ///
    /// When a collision occurs, the appropriate
    /// velocity is reversed or adjusted.
    ///
    /// The method also updates the score when
    /// bricks are damaged or destroyed.
    /// </summary>
    private void UpdateBall()
    {

        
        // ----------------------------------------------------
        // STEP 1: STORE PREVIOUS POSITION
        // ----------------------------------------------------

        // Previous horizontal position.
        float oldX = ballX;

        // Previous vertical position.
        float oldY = ballY;

        // ----------------------------------------------------
        // STEP 2: MOVE THE BALL
        // ----------------------------------------------------

        // Move the ball horizontally.
        ballX += velocityX;

        // Move the ball vertically.
        ballY += velocityY;

        // ----------------------------------------------------
        // STEP 3: LEFT WALL COLLISION
        // ----------------------------------------------------

        // Check whether the ball touches the left wall.
        if (ballX - BallRadius <= 0)
        {
            PlaySound("wall.wav");
            // Keep the ball inside the game area.
            ballX = BallRadius;

            // Make the ball move right.
            velocityX = Math.Abs(velocityX);
        }

        // ----------------------------------------------------
        // STEP 4: RIGHT WALL COLLISION
        // ----------------------------------------------------

        // Check whether the ball touches the right wall.
        if (ballX + BallRadius >= gameWidth)
        {
            PlaySound("wall.wav");
            // Keep the ball inside the right boundary.
            ballX = gameWidth - BallRadius;

            // Make the ball move left.
            velocityX = -Math.Abs(velocityX);
        }

        // ----------------------------------------------------
        // STEP 5: TOP WALL COLLISION
        // ----------------------------------------------------

        // Check whether the ball touches the top wall.
        if (ballY - BallRadius <= 0)
        {
            PlaySound("wall.wav");
            // Keep the ball inside the top boundary.
            ballY = BallRadius;

            // Make the ball move downward.
            velocityY = Math.Abs(velocityY);
        }

        // ----------------------------------------------------
        // STEP 6: BALL FALLS BELOW THE PADDLE
        // ----------------------------------------------------

        // Check whether the entire ball has moved
        // below the bottom of the playing field.
        if (ballY - BallRadius > gameHeight)
        {
   
            // Remove one life.
            LoseLife();

            // Stop this update.
            return;
        }

        // ----------------------------------------------------
        // STEP 7: PADDLE COLLISION
        // ----------------------------------------------------

        // A paddle collision occurs when:
        //
        // 1. The ball is moving downward.
        // 2. The ball crosses the top of the paddle.
        // 3. The ball overlaps the paddle horizontally.

        bool hitsPaddle =
            velocityY > 0 &&
            oldY + BallRadius <= paddleY &&
            ballY + BallRadius >= paddleY &&
            ballX + BallRadius >= paddleX &&
            ballX - BallRadius <= paddleX + paddleWidth;

        if (hitsPaddle)
        {
            PlaySound("bounce.wav");
            // Position the ball above the paddle.
            ballY = paddleY - BallRadius;

            // Calculate the centre of the paddle.
            float paddleCentre =
                paddleX + paddleWidth / 2;

            // Calculate the collision position.
            //
            // -1 represents the left side.
            //  0 represents the centre.
            // +1 represents the right side.
            float hitPosition =
                (ballX - paddleCentre)
                / (paddleWidth / 2);

            // Limit the value to the valid range.
            hitPosition = Math.Clamp(
                hitPosition,
                -1f,
                1f);

            // Get the current ball speed.
            float speed = GetBallSpeed();

            // Change horizontal velocity depending
            // on where the ball hits the paddle.
            velocityX = hitPosition * speed * 0.85f;

            // Calculate upward vertical velocity.
            //
            // This maintains approximately the same
            // overall speed after bouncing.
            velocityY = -MathF.Sqrt(
                Math.Max(
                    1,
                    speed * speed
                    - velocityX * velocityX));
        }

        // ----------------------------------------------------
        // STEP 8: BRICK COLLISION
        // ----------------------------------------------------

        // Loop backwards through the brick collection.
        //
        // This allows bricks to be removed safely.
        for (int i = bricks.Count - 1; i >= 0; i--)
        {
            // Get the current brick.
            Brick brick = bricks[i];

            // Skip the brick if no collision occurs.
            if (!BallIntersectsBrick(brick))
                continue;

            // Reduce the brick's health.
            brick.Health--;
            PlaySound("brick.wav");
            // Get the brick's rectangular boundaries.
            RectF r = brick.Bounds;

            // Check whether the ball approached
            // the brick from above.
            bool hitFromTop =
                oldY + BallRadius <= r.Top;

            // Check whether the ball approached
            // the brick from below.
            bool hitFromBottom =
                oldY - BallRadius >= r.Bottom;

            // Handle vertical collisions.
            if (hitFromTop || hitFromBottom)
            {
                // Reverse vertical movement.
                velocityY = -velocityY;

                // Move the ball outside the brick.
                ballY = hitFromTop
                    ? r.Top - BallRadius
                    : r.Bottom + BallRadius;
            }
            else
            {
                // Reverse horizontal movement.
                velocityX = -velocityX;

                // Restore the previous horizontal position.
                ballX = oldX;
            }

            // ------------------------------------------------
            // STEP 9: UPDATE BRICK HEALTH
            // ------------------------------------------------

            // If the brick has no remaining health,
            // remove it from the game.
            if (brick.Health <= 0)
            {
                // Remove the destroyed brick.
                bricks.RemoveAt(i);

                // Award points for destroying the brick.
                score += 10 * level;

                // Increase the destroyed-brick counter.
                destroyedBricks++;

                // Check whether a power-up is available.
                CheckPowerUps();
            }
            else
            {
                // Award points for damaging a strong brick.
                score += 5;
            }

            // Update the scoreboard.
            UpdateDisplay();

            // Process one brick collision per update.
            break;
        }

        // ----------------------------------------------------
        // STEP 10: CHECK LEVEL COMPLETION
        // ----------------------------------------------------

        // If no bricks remain, the level is complete.
        if (bricks.Count == 0)
        {
            CompleteLevel();
        }
    }

    // ========================================================
    // SECTION 19: BALL AND BRICK COLLISION DETECTION
    // ========================================================

    /// <summary>
    /// Checks whether the circular ball overlaps
    /// a rectangular brick.
    ///
    /// The method finds the closest point on the
    /// rectangle to the centre of the ball.
    ///
    /// It then calculates the squared distance
    /// between that point and the ball centre.
    ///
    /// If the squared distance is less than or equal
    /// to the squared ball radius, a collision exists.
    ///
    /// Squared distances are used to avoid an
    /// unnecessary square-root calculation.
    /// </summary>
    /// <param name="brick">
    /// The brick being checked for collision.
    /// </param>
    /// <returns>
    /// True if the ball touches the brick.
    /// False otherwise.
    /// </returns>
    private bool BallIntersectsBrick(Brick brick)
    {
        // Get the brick's rectangular boundaries.
        RectF r = brick.Bounds;

        // Find the closest horizontal point
        // on the rectangle to the ball.
        float nearestX = Math.Clamp(
            ballX,
            r.Left,
            r.Right);

        // Find the closest vertical point
        // on the rectangle to the ball.
        float nearestY = Math.Clamp(
            ballY,
            r.Top,
            r.Bottom);

        // Calculate horizontal distance.
        float distanceX = ballX - nearestX;

        // Calculate vertical distance.
        float distanceY = ballY - nearestY;

        // Compare squared distance with squared radius.
        return distanceX * distanceX
            + distanceY * distanceY
            <= BallRadius * BallRadius;
    }

    // ========================================================
    // SECTION 20: LOSING A LIFE
    // ========================================================

    /// <summary>
    /// Handles the player losing a life.
    ///
    /// A life is lost when the ball passes
    /// below the paddle.
    ///
    /// If lives remain, the ball and paddle reset.
    ///
    /// If no lives remain, the game ends.
    /// </summary>
    private void LoseLife()
    {
        PlaySound("life.wav");
        // Remove one life.
        lives--;

        // Update the lives label.
        UpdateDisplay();

        // Check whether the player has no lives left.
        if (lives <= 0)
        {
            // End the game.
            EndGame();

            return;
        }

        // Reset the ball and paddle.
        ResetBallAndPaddle();

        // Inform the player.
        StatusLabel.Text = "Life lost! Keep going.";
    }

    // ========================================================
    // SECTION 21: GAME OVER
    // ========================================================

    /// <summary>
    /// Ends the game when the player loses all lives.
    ///
    /// The timer is stopped.
    ///
    /// The game state changes to GameOver.
    ///
    /// The current score is saved.
    ///
    /// A Game Over menu is displayed.
    /// </summary>
    private async void EndGame()
    {
        StopBackgroundMusic();
        PlaySound("gameover.wav");
        // Stop ball movement.
        gameTimer.Stop();

        // Change the game state.
        gameState = GameState.GameOver;

        // Save the player's progress.
        await SaveGameAsync();

        // Display the Game Over menu.
        ShowMenu(
            "GAME OVER",
            $"Final Score: {score}\n" +
            $"Highest Score: {saveData.HighestScore}");
    }

    // ========================================================
    // SECTION 22: LEVEL COMPLETION
    // ========================================================

    /// <summary>
    /// Handles the completion of a level.
    ///
    /// A level is complete when all bricks
    /// have been destroyed.
    ///
    /// The method:
    ///
    /// 1. Stops the timer.
    /// 2. Updates the unlocked level.
    /// 3. Saves the best score.
    /// 4. Saves progress to JSON.
    /// 5. Displays the next-level menu.
    ///
    /// After level three, the player wins.
    /// </summary>
    private async void CompleteLevel()
    {
        StopBackgroundMusic();
        PlaySound("win.wav");
        // Stop the game timer.
        gameTimer.Stop();

        // Change the game state.
        gameState = GameState.LevelComplete;

        // Unlock the next level.
        //
        // Math.Min prevents unlocking a level
        // above the maximum level.
        saveData.UnlockedLevel = Math.Max(
            saveData.UnlockedLevel,
            Math.Min(level + 1, MaximumLevel));

        // Check whether this level has a saved score.
        if (!saveData.BestLevelScores.ContainsKey(level))
        {
            // Store the first score for this level.
            saveData.BestLevelScores[level] = score;
        }
        else
        {
            // Keep the highest score achieved.
            saveData.BestLevelScores[level] = Math.Max(
                saveData.BestLevelScores[level],
                score);
        }

        // Save progress.
        await SaveGameAsync();

        // Check whether the final level is complete.
        if (level >= MaximumLevel)
        {
            // Change the game state to Won.
            gameState = GameState.Won;

            // Display the winning menu.
            ShowMenu(
                "YOU WIN!",
                $"All levels completed!\n" +
                $"Final Score: {score}");
        }
        else
        {
            // Display the level-complete menu.
            ShowMenu(
                "LEVEL COMPLETE!",
                $"Level {level} completed!\n" +
                $"Score: {score}");

            // Hide the normal start button.
            StartButton.IsVisible = false;

            // Show the next-level button.
            NextLevelButton.IsVisible = true;
        }
    }

    // ========================================================
    // SECTION 23: PAUSE AND RESUME
    // ========================================================

    /// <summary>
    /// Pauses or resumes the game.
    ///
    /// When the game is Playing:
    ///
    /// - The timer stops.
    /// - The state changes to Paused.
    /// - The button displays RESUME.
    ///
    /// When the game is Paused:
    ///
    /// - The timer starts again.
    /// - The state changes to Playing.
    /// - The button displays PAUSE.
    /// </summary>
    private void PauseGame()
    {
        
        
        // Check whether the game is currently playing.
        if (gameState == GameState.Playing)
        {
            PauseBackgroundMusic();

            // Change the state to Paused.
            gameState = GameState.Paused;

            // Stop the timer.
            gameTimer.Stop();

            // Change the button text.
            PauseButton.Text = "RESUME";

            // Display a status message.
            StatusLabel.Text = "Game paused";
        }
        else if (gameState == GameState.Paused)
        {
            StartBackgroundMusic();
            // Change the state back to Playing.
            gameState = GameState.Playing;
 
            // Restart the timer.
            gameTimer.Start();

            // Restore the button text.
            PauseButton.Text = "PAUSE";

            // Display a status message.
            StatusLabel.Text = "Game resumed";
        }
    }

    // ========================================================
    // SECTION 24: DISPLAYING THE MENU
    // ========================================================

    /// <summary>
    /// Displays the game menu.
    ///
    /// The title and message are provided
    /// as method parameters.
    ///
    /// This allows the same menu to be used for:
    ///
    /// - Starting the game.
    /// - Game Over.
    /// - Level completion.
    /// - Winning the game.
    /// </summary>
    /// <param name="title">
    /// Main heading displayed in the menu.
    /// </param>
    /// <param name="message">
    /// Additional information displayed below the heading.
    /// </param>
    private void ShowMenu(string title, string message)
    {
        // Make the menu visible.
        MenuPanel.IsVisible = true;

        // Update the menu heading.
        MenuTitle.Text = title;

        // Update the menu description.
        MenuMessage.Text = message;

        // Show the start button.
        StartButton.IsVisible = true;

        // Set the start button text.
        StartButton.Text = "START GAME";

        // Hide the next-level button by default.
        NextLevelButton.IsVisible = false;
    }

    // ========================================================
    // SECTION 25: ADDITIONAL GAMEPLAY FEATURES
    // ========================================================

    /// <summary>
    /// Checks whether the player has earned a power-up.
    ///
    /// The game includes two additional gameplay features:
    ///
    /// FEATURE 1: WIDE PADDLE
    ///
    /// After destroying four bricks, the paddle
    /// becomes wider temporarily.
    ///
    /// FEATURE 2: EXTRA LIFE
    ///
    /// After destroying eight bricks, the player
    /// receives one additional life.
    ///
    /// Each power-up can activate once per level.
    /// </summary>
    private void CheckPowerUps()
    {
        
        // ----------------------------------------------------
        // FEATURE 1: WIDE PADDLE
        // ----------------------------------------------------

        // Activate after four destroyed bricks.
        if (destroyedBricks >= 4 && !widePaddleActivated)
        {
            PlaySound("powerup.wav");
            // Prevent repeated activation in this level.
            widePaddleActivated = true;

            // Increase the paddle width by 50%.
            paddleWidth = BasePaddleWidth * 1.5f;

            // Keep the paddle inside the game area.
            paddleX = Math.Clamp(
                paddleX,
                0,
                Math.Max(0, gameWidth - paddleWidth));

            // Activate the power-up for 600 timer updates.
            //
            // At approximately 60 updates per second,
            // this lasts about ten seconds.
            widePaddleTicks = 600;

            // Display a message.
            StatusLabel.Text = "POWER-UP: Wide paddle!";
        }

        // ----------------------------------------------------
        // FEATURE 2: EXTRA LIFE
        // ----------------------------------------------------

        // Activate after eight destroyed bricks.
        if (destroyedBricks >= 8 && !extraLifeActivated)
        {
            PlaySound("powerup.wav");
            // Prevent repeated activation in this level.
            extraLifeActivated = true;

            // Give the player one extra life.
            lives++;

            // Display a message.
            StatusLabel.Text = "POWER-UP: Extra life!";

            // Update the lives label.
            UpdateDisplay();
        }
    }

    // ========================================================
    // SECTION 26: POWER-UP DURATION
    // ========================================================

    /// <summary>
    /// Updates the duration of temporary power-ups.
    ///
    /// The wide-paddle power-up uses a countdown.
    ///
    /// Each timer update reduces the countdown by one.
    ///
    /// When the countdown reaches zero,
    /// the paddle returns to its normal width.
    /// </summary>
    private void UpdatePowerUps()
    {
        // Stop if no temporary power-up is active.
        if (widePaddleTicks <= 0)
            return;

        // Reduce the remaining duration.
        widePaddleTicks--;

        // Check whether the power-up has expired.
        if (widePaddleTicks == 0)
        {
            // Restore the normal paddle width.
            paddleWidth = BasePaddleWidth;

            // Keep the paddle within the game area.
            paddleX = Math.Clamp(
                paddleX,
                0,
                Math.Max(0, gameWidth - paddleWidth));

            // Inform the player.
            StatusLabel.Text = "Wide paddle expired";
        }
    }

    // ========================================================
    // SECTION 27: PADDLE MOVEMENT
    // ========================================================

    /// <summary>
    /// Moves the paddle horizontally.
    ///
    /// A negative movement value moves the paddle left.
    ///
    /// A positive movement value moves the paddle right.
    ///
    /// Math.Clamp prevents the paddle from moving
    /// outside the game boundaries.
    /// </summary>
    /// <param name="movement">
    /// Distance and direction of paddle movement.
    /// </param>
    private void MovePaddle(float movement)
    {
        // Only allow movement during active gameplay.
        if (gameState != GameState.Playing)
            return;

        // Change the horizontal position.
        paddleX += movement;

        // Keep the paddle inside the playing area.
        paddleX = Math.Clamp(
            paddleX,
            0,
            Math.Max(0, gameWidth - paddleWidth));

        // Update the graphical position.
        UpdateDrawable();

        // Redraw the game.
        GameView.Invalidate();
    }

    // ========================================================
    // SECTION 28: TOUCH PADDLE MOVEMENT
    // ========================================================

    /// <summary>
    /// Moves the paddle to a specified horizontal position.
    ///
    /// This method is used for touchscreen controls.
    ///
    /// The paddle is centred around the touch position.
    ///
    /// The paddle is prevented from leaving the screen.
    /// </summary>
    /// <param name="position">
    /// Horizontal position selected by the player.
    /// </param>
    private void MovePaddleTo(float position)
    {
        // Only move the paddle during gameplay.
        if (gameState != GameState.Playing)
            return;

        // Centre the paddle around the touch position.
        paddleX = position - paddleWidth / 2;

        // Keep the paddle inside the playing area.
        paddleX = Math.Clamp(
            paddleX,
            0,
            Math.Max(0, gameWidth - paddleWidth));

        // Update the graphical position.
        UpdateDrawable();

        // Redraw the game.
        GameView.Invalidate();
    }

    // ========================================================
    // SECTION 29: TOUCH EVENTS
    // ========================================================

    /// <summary>
    /// Handles the beginning of a touch interaction.
    ///
    /// When the player touches the game area,
    /// the paddle moves towards the touch position.
    /// </summary>
    private void GameView_StartInteraction(
        object sender,
        TouchEventArgs e)
    {
        // Check whether a touch position exists.
        if (e.Touches.Length > 0)
        {
            // Move the paddle to the touch position.
            MovePaddleTo(e.Touches[0].X);
        }
    }

    /// <summary>
    /// Handles dragging interactions.
    ///
    /// As the player drags a finger across the screen,
    /// the paddle follows the horizontal movement.
    ///
    /// This provides touchscreen paddle control.
    /// </summary>
    private void GameView_DragInteraction(
        object sender,
        TouchEventArgs e)
    {
        // Check whether a touch position exists.
        if (e.Touches.Length > 0)
        {
            // Update the paddle position.
            MovePaddleTo(e.Touches[0].X);
        }
    }

    // ========================================================
    // SECTION 30: LEFT MOVEMENT BUTTON
    // ========================================================

    /// <summary>
    /// Handles the left movement button.
    ///
    /// Each click moves the paddle left
    /// by the PaddleSpeed value.
    /// </summary>
    private void LeftButton_Clicked(
        object sender,
        EventArgs e)
    {
        MovePaddle(-PaddleSpeed);
    }

    // ========================================================
    // SECTION 31: RIGHT MOVEMENT BUTTON
    // ========================================================

    /// <summary>
    /// Handles the right movement button.
    ///
    /// Each click moves the paddle right
    /// by the PaddleSpeed value.
    /// </summary>
    private void RightButton_Clicked(
        object sender,
        EventArgs e)
    {
        MovePaddle(PaddleSpeed);
    }

    // ========================================================
    // SECTION 32: START BUTTON
    // ========================================================

    /// <summary>
    /// Starts a new game when the player
    /// presses the START GAME button.
    /// </summary>
    private void StartButton_Clicked(
        object sender,
        EventArgs e)
    {
        StartGame();
    }

    // ========================================================
    // SECTION 33: NEXT LEVEL BUTTON
    // ========================================================

    /// <summary>
    /// Starts the next level after the player
    /// successfully completes the current level.
    ///
    /// The level number is increased by one.
    ///
    /// The method prevents progression beyond
    /// the maximum level.
    /// </summary>
    private void NextLevelButton_Clicked(
        object sender,
        EventArgs e)
    {
        // Check whether another level exists.
        if (level < MaximumLevel)
        {
            // Increase the level number.
            level++;

            // Start the new level.
            StartLevel();
        }
    }

    // ========================================================
    // SECTION 34: PAUSE BUTTON
    // ========================================================

    /// <summary>
    /// Handles the pause and resume button.
    ///
    /// The PauseGame method determines whether
    /// the game should pause or resume.
    /// </summary>
    private void PauseButton_Clicked(
        object sender,
        EventArgs e)
    {
        PauseGame();
    }

    // ========================================================
    // SECTION 35: SETTINGS BUTTON
    // ========================================================

    /// <summary>
    /// Opens or closes the settings panel.
    ///
    /// If the game is currently playing,
    /// it is paused before opening settings.
    ///
    /// This prevents the player from losing
    /// a life while changing settings.
    /// </summary>
    private void SettingsButton_Clicked(
        object sender,
        EventArgs e)
    {
        // Pause active gameplay.
        if (gameState == GameState.Playing)
        {
            PauseGame();
        }

        // Toggle the settings panel visibility.
        SettingsPanel.IsVisible = !SettingsPanel.IsVisible;
    }

    // ========================================================
    // SECTION 36: CLOSE SETTINGS
    // ========================================================

    /// <summary>
    /// Closes the settings panel.
    ///
    /// The game remains paused if it was paused
    /// before the settings panel was closed.
    ///
    /// The player can resume using the Resume button.
    /// </summary>
    private void CloseSettingsButton_Clicked(
        object sender,
        EventArgs e)
    {
        SettingsPanel.IsVisible = false;
    }

    // ========================================================
    // SECTION 37: SETTINGS CHANGED
    // ========================================================

    /// <summary>
    /// Runs whenever the player changes a setting.
    ///
    /// The method reads:
    ///
    /// - Difficulty.
    /// - Paddle colour.
    /// - Dark theme.
    ///
    /// The selected values are stored in GameSaveData.
    ///
    /// Settings are applied immediately and saved
    /// to the local JSON file.
    /// </summary>
    private async void SettingChanged(
        object sender,
        EventArgs e)
    {

        // Do not process events while restoring settings.
        if (loadingSettings)
            return;

        // Ensure both Picker controls have valid selections.
        if (DifficultyPicker.SelectedIndex < 0 ||
            ColourPicker.SelectedIndex < 0)
            return;

        // Save the selected difficulty.
        saveData.Difficulty =
            DifficultyPicker.SelectedIndex;

        // Save the selected paddle colour.
        saveData.PaddleColour =
            ColourPicker.SelectedIndex;

        // Save the selected theme.
        saveData.DarkTheme =
            DarkThemeSwitch.IsToggled;

        saveData.SoundEnabled = soundEnabled;

        saveData.MusicEnabled = musicEnabled;

        // Apply the settings to the game.
        ApplySettings();

        // Save the updated settings to the JSON file.
        //
        // Only one save operation is required because
        // SaveGameAsync() already saves all properties
        // contained in the GameSaveData object.
        await SaveGameAsync();
    }

    // ========================================================
    // SECTION 38: APPLY SETTINGS
    // ========================================================

    /// <summary>
    /// Applies the player's selected settings.
    ///
    /// The method updates:
    ///
    /// 1. Difficulty Picker.
    /// 2. Paddle colour Picker.
    /// 3. Dark theme Switch.
    /// 4. Drawable background.
    /// 5. Paddle colour.
    ///
    /// The loadingSettings flag prevents unnecessary
    /// settings events while restoring saved values.
    /// </summary>
    private void ApplySettings()
    {
        // ============================================================
        // RESTORE AUDIO SETTINGS
        // ============================================================

        // Restore the saved sound effects preference.
        //
        // The soundEnabled variable controls whether
        // gameplay sound effects are allowed to play.
        soundEnabled = saveData.SoundEnabled;

        // Restore the saved background music preference.
        //
        // The musicEnabled variable controls whether
        // background music is allowed to play.
        musicEnabled = saveData.MusicEnabled;

        // Update the Sound Effects switch.
        //
        // This ensures that the visual switch position
        // matches the value loaded from the JSON file.
        SoundSwitch.IsToggled = soundEnabled;

        // Update the Background Music switch.
        //
        // This ensures that the music switch displays
        // the player's previously saved preference.
        MusicSwitch.IsToggled = musicEnabled;
        // Prevent settings events during restoration.
        loadingSettings = true;

        // Restore difficulty.
        DifficultyPicker.SelectedIndex =
            Math.Clamp(saveData.Difficulty, 0, 2);

        // Restore paddle colour selection.
        ColourPicker.SelectedIndex =
            Math.Clamp(saveData.PaddleColour, 0, 2);

        // Restore the theme setting.
        DarkThemeSwitch.IsToggled =
            saveData.DarkTheme;

        // Apply the theme to the drawable.
        drawable.DarkTheme =
            saveData.DarkTheme;

        // Select the paddle colour.
        drawable.PaddleColour =
            saveData.PaddleColour switch
            {
                1 => Colors.LimeGreen,
                2 => Colors.Orange,
                _ => Colors.DeepSkyBlue
            };

        // Update the game area background.
        GameArea.BackgroundColor =
            saveData.DarkTheme
                ? Color.FromArgb("#101827")
                : Color.FromArgb("#E2E8F0");

        // Allow settings events again.
        loadingSettings = false;

        // Refresh the graphics.
        GameView.Invalidate();
    }

    // ========================================================
    // SECTION 39: CUSTOM PADDLE IMAGE
    // ========================================================

    /// <summary>
    /// Allows the player to select a custom paddle image.
    ///
    /// The method uses the .NET MAUI FilePicker.
    ///
    /// The player can select a PNG or JPEG image.
    ///
    /// The selected file is copied into the
    /// application's private data directory.
    ///
    /// The copied image is used as the paddle.
    ///
    /// Its file path is saved in JSON so that
    /// the image can be restored later.
    ///
    /// Exception handling prevents the application
    /// from crashing if image selection fails.
    /// </summary>
    private async void ChooseImageButton_Clicked(
        object sender,
        EventArgs e)
    {
        try
        {
            // Open the device's file picker.
            FileResult? result =
                await FilePicker.Default.PickAsync(
                    new PickOptions
                    {
                        // Display a title in the file picker.
                        PickerTitle = "Choose a paddle image",

                        // Restrict selection to image files.
                        FileTypes = FilePickerFileType.Images
                    });

            // Stop if the player cancels selection.
            if (result == null)
                return;

            // Get the file extension.
            string extension =
                Path.GetExtension(result.FileName)
                .ToLowerInvariant();

            // Only accept PNG and JPEG images.
            if (extension != ".png" &&
                extension != ".jpg" &&
                extension != ".jpeg")
            {
                // Display an error message.
                await DisplayAlertAsync(
                    "Invalid Image",
                    "Please select a PNG or JPEG image.",
                    "OK");

                return;
            }

            // Create a destination path inside
            // the application's data directory.
            string destination = Path.Combine(
                FileSystem.AppDataDirectory,
                "custom_paddle" + extension);

            // Open the selected image for reading.
            await using (
                Stream source = await result.OpenReadAsync())
            {
                // Create the destination file.
                await using (
                    FileStream target = File.Create(destination))
                {
                    // Copy the image into application storage.
                    await source.CopyToAsync(target);
                }
            }

            // Store the copied image path.
            saveData.PaddleImagePath = destination;

            // Load the image into the game.
            LoadCustomPaddle();

            // Save the new image path.
            await SaveGameAsync();

            // Inform the player.
            StatusLabel.Text = "Custom paddle selected!";
        }
        catch (Exception)
        {
            // Handle file access and image loading errors.
            await DisplayAlertAsync(
                "Image Error",
                "The selected image could not be loaded.",
                "OK");
        }
    }

    // ========================================================
    // SECTION 40: LOAD CUSTOM PADDLE
    // ========================================================

    /// <summary>
    /// Loads the player's custom paddle image.
    ///
    /// The method checks whether the saved image
    /// path exists.
    ///
    /// If the image exists, it is displayed.
    ///
    /// If the image is missing or invalid,
    /// the game uses the standard coloured paddle.
    /// </summary>
    private void LoadCustomPaddle()
    {
        // Read the saved image path.
        string path = saveData.PaddleImagePath;

        // Check whether a valid image file exists.
        if (string.IsNullOrWhiteSpace(path) ||
            !File.Exists(path))
        {
            // Use the normal paddle.
            drawable.UseCustomPaddle = false;

            // Hide the custom image.
            CustomPaddleImage.IsVisible = false;

            return;
        }

        try
        {
            // Load the image from the saved file.
            CustomPaddleImage.Source =
                ImageSource.FromFile(path);

            // Make the image visible.
            CustomPaddleImage.IsVisible = true;

            // Stop drawing the normal paddle.
            drawable.UseCustomPaddle = true;

            // Position the image over the paddle.
            UpdateCustomPaddlePosition();
        }
        catch (Exception)
        {
            // Restore the normal paddle if loading fails.
            drawable.UseCustomPaddle = false;

            CustomPaddleImage.IsVisible = false;
        }
    }

    // ========================================================
    // SECTION 41: UPDATE CUSTOM PADDLE POSITION
    // ========================================================

    /// <summary>
    /// Updates the position and size of the
    /// selected custom paddle image.
    ///
    /// The image follows the paddle's movement.
    ///
    /// The image also changes width when the
    /// wide-paddle power-up is active.
    /// </summary>
    private void UpdateCustomPaddlePosition()
    {
        // Stop if the normal paddle is being used.
        if (!drawable.UseCustomPaddle)
            return;

        // Set the image position and dimensions.
        AbsoluteLayout.SetLayoutBounds(
            CustomPaddleImage,
            new Rect(
                paddleX,
                paddleY,
                paddleWidth,
                PaddleHeight));
    }

    // ========================================================
    // SECTION 42: SAVE GAME DATA
    // ========================================================

    /// <summary>
    /// Saves the player's progress and settings.
    ///
    /// The application uses JSON because it is
    /// a structured and readable data format.
    ///
    /// The method:
    ///
    /// 1. Updates the highest score.
    /// 2. Creates a copy of the save data.
    /// 3. Converts the data into JSON.
    /// 4. Writes JSON to a local file.
    /// 5. Handles file-writing errors.
    ///
    /// SemaphoreSlim prevents overlapping writes.
    ///
    /// Async file operations help avoid blocking
    /// the application's user interface.
    /// </summary>
    private async Task SaveGameAsync()
    {
        
        // Update the highest score.
        saveData.HighestScore = Math.Max(
            saveData.HighestScore,
            score);

        // ============================================================
        // CREATE A SNAPSHOT OF THE PLAYER'S SAVE DATA
        // ============================================================
        //
        // A snapshot is a separate copy of the current save data.
        //
        // This snapshot contains all information that must
        // be written into the JSON file.
        //
        // Creating a snapshot helps prevent changes to the
        // original data during asynchronous file operations.
        //
        // The snapshot includes:
        //
        // 1. Highest score.
        // 2. Unlocked levels.
        // 3. Best scores for individual levels.
        // 4. Difficulty setting.
        // 5. Paddle colour.
        // 6. Dark theme.
        // 7. Custom paddle image path.
        // 8. Sound effects preference.
        // 9. Background music preference.
        //

        GameSaveData snapshot = new()
        {
            // Store the highest score achieved.
            HighestScore = saveData.HighestScore,

            // Store the highest unlocked level.
            UnlockedLevel = saveData.UnlockedLevel,

            // Create a separate copy of the level scores.
            BestLevelScores =
                new Dictionary<int, int>(
                    saveData.BestLevelScores),

            // Store the selected difficulty.
            Difficulty = saveData.Difficulty,

            // Store the selected paddle colour.
            PaddleColour = saveData.PaddleColour,

            // Store the selected dark/light theme.
            DarkTheme = saveData.DarkTheme,

            // Store the location of the custom paddle image.
            PaddleImagePath = saveData.PaddleImagePath,

            // Store whether gameplay sound effects are enabled.
            //
            // This value is updated whenever the player
            // changes the Sound Effects switch.
            SoundEnabled = saveData.SoundEnabled,

            // Store whether background music is enabled.
            //
            // This value is updated whenever the player
            // changes the Background Music switch.
            MusicEnabled = saveData.MusicEnabled
        };

        // Wait until another save operation finishes.
        await saveLock.WaitAsync();

        try
        {
            // Convert the object into formatted JSON.
            string json = JsonSerializer.Serialize(
                snapshot,
                new JsonSerializerOptions
                {
                    // Make the JSON easier to read.
                    WriteIndented = true
                });

            // Write JSON to the local save file.
            await File.WriteAllTextAsync(
                saveFilePath,
                json);
        }
        catch (Exception)
        {
            // Display a warning if saving fails.
            //
            // The application continues running.
            StatusLabel.Text =
                "Warning: Progress could not be saved.";
        }
        finally
        {
            // Release the lock so another save
            // operation can begin.
            saveLock.Release();
        }
    }

    // ========================================================
    // SECTION 43: LOAD GAME DATA
    // ========================================================

    /// <summary>
    /// Loads previously saved game data.
    ///
    /// The method:
    ///
    /// 1. Checks whether the JSON file exists.
    /// 2. Reads the JSON file.
    /// 3. Converts JSON into a GameSaveData object.
    /// 4. Restores the saved values.
    /// 5. Loads the custom paddle image.
    ///
    /// If the file does not exist, default values are used.
    ///
    /// If the file is corrupted, the application
    /// restores default values instead of crashing.
    /// </summary>
    private async Task LoadGameAsync()
    {
        try
        {
            // Check whether a save file exists.
            if (!File.Exists(saveFilePath))
            {
                // Create default save data.
                saveData = new GameSaveData();

                return;
            }

            // Read the JSON file.
            string json =
                await File.ReadAllTextAsync(saveFilePath);

            // Convert JSON into a GameSaveData object.
            saveData =
                JsonSerializer.Deserialize<GameSaveData>(json)
                ?? new GameSaveData();

            // Ensure the score dictionary exists.
            saveData.BestLevelScores ??=
                new Dictionary<int, int>();

            // Keep the unlocked level within
            // the valid range of one to three.
            saveData.UnlockedLevel = Math.Clamp(
                saveData.UnlockedLevel,
                1,
                MaximumLevel);

            // Restore the custom paddle image.
            LoadCustomPaddle();
        }
        catch (Exception)
        {
            // Restore default data if loading fails.
            saveData = new GameSaveData();

            // Inform the player.
            StatusLabel.Text =
                "Saved data could not be loaded. " +
                "Defaults restored.";
        }
    }

    // ========================================================
    // SECTION 44: UPDATE SCOREBOARD
    // ========================================================

    /// <summary>
    /// Updates the scoreboard displayed in XAML.
    ///
    /// The method converts numeric values into strings
    /// because Label.Text stores text.
    ///
    /// It updates:
    ///
    /// - Current score.
    /// - Remaining lives.
    /// - Current level.
    /// </summary>
    private void UpdateDisplay()
    {
        // Display the current score.
        ScoreLabel.Text = score.ToString();

        // Display the remaining lives.
        LivesLabel.Text = lives.ToString();

        // Display the current level.
        LevelLabel.Text = level.ToString();
    }

    // ========================================================
    // SECTION 45: UPDATE DRAWABLE
    // ========================================================

    /// <summary>
    /// Copies the current game positions into
    /// the BreakoutDrawable object.
    ///
    /// The drawable uses these values when
    /// drawing the game.
    ///
    /// This method also updates the position
    /// of the custom paddle image.
    /// </summary>
    private void UpdateDrawable()
    {
        // Update the ball's horizontal position.
        drawable.BallX = ballX;

        // Update the ball's vertical position.
        drawable.BallY = ballY;

        // Update the ball radius.
        drawable.BallRadius = BallRadius;

        // Update the paddle's horizontal position.
        drawable.PaddleX = paddleX;

        // Update the paddle's vertical position.
        drawable.PaddleY = paddleY;

        // Update the paddle width.
        drawable.PaddleWidth = paddleWidth;

        // Update the paddle height.
        drawable.PaddleHeight = PaddleHeight;

        // Update the custom paddle image position.
        UpdateCustomPaddlePosition();
    }

    // ========================================================
    // SECTION 46: RESPONSIVE GAME AREA
    // ========================================================

    /// <summary>
    /// Handles changes in the game area's dimensions.
    ///
    /// This event is important because the application
    /// must work on different screen sizes.
    ///
    /// The method runs when:
    ///
    /// - The page is first displayed.
    /// - A Windows application window is resized.
    /// - The available game area changes.
    ///
    /// The method:
    ///
    /// 1. Reads the new width and height.
    /// 2. Detects the first layout.
    /// 3. Creates bricks during initial layout.
    /// 4. Adjusts ball and paddle positions.
    /// 5. Resizes the brick layout.
    /// 6. Refreshes the graphics.
    /// </summary>
    private void GameArea_SizeChanged(
        object sender,
        EventArgs e)
    {
        // Read the new width of the game area.
        float newWidth = (float)GameArea.Width;

        // Read the new height of the game area.
        float newHeight = (float)GameArea.Height;

        // Ignore invalid dimensions.
        if (newWidth <= 0 || newHeight <= 0)
            return;

        // Check whether this is the first valid layout.
        bool firstLayout =
            gameWidth <= 0 || gameHeight <= 0;

        // Store the previous dimensions.
        float oldWidth = gameWidth;

        float oldHeight = gameHeight;

        // Update the game dimensions.
        gameWidth = newWidth;

        gameHeight = newHeight;

        // ----------------------------------------------------
        // FIRST LAYOUT
        // ----------------------------------------------------

        if (firstLayout)
        {
            // Create the initial bricks.
            CreateBricks();

            // Position the ball and paddle.
            ResetBallAndPaddle();
        }
        else
        {
            // ------------------------------------------------
            // WINDOW RESIZING
            // ------------------------------------------------

            // Calculate horizontal scaling.
            float scaleX = gameWidth / oldWidth;

            // Calculate vertical scaling.
            float scaleY = gameHeight / oldHeight;

            // Adjust the ball's horizontal position.
            ballX *= scaleX;

            // Adjust the ball's vertical position.
            ballY *= scaleY;

            // Adjust the paddle's horizontal position.
            paddleX *= scaleX;

            // Keep the paddle near the bottom.
            paddleY = gameHeight - 35;

            // Prevent the paddle from leaving the screen.
            paddleX = Math.Clamp(
                paddleX,
                0,
                Math.Max(0, gameWidth - paddleWidth));

            // Resize existing bricks.
            ResizeBricks(scaleX);
        }

        // Update drawable positions.
        UpdateDrawable();

        // Refresh the game graphics.
        GameView.Invalidate();
    }

    // ========================================================
    // SECTION 47: RESIZING BRICKS
    // ========================================================

    /// <summary>
    /// Adjusts the horizontal positions and widths
    /// of existing bricks when the game area changes size.
    ///
    /// The method preserves:
    ///
    /// - Remaining bricks.
    /// - Brick health.
    /// - Brick colours.
    ///
    /// Only horizontal dimensions are scaled.
    ///
    /// This avoids restarting the level when
    /// the application window is resized.
    /// </summary>
    /// <param name="scaleX">
    /// Horizontal scaling factor calculated from
    /// the new and previous game area widths.
    /// </param>
    private void ResizeBricks(float scaleX)
    {
        // Loop through all remaining bricks.
        foreach (Brick brick in bricks)
        {
            // Store the previous rectangle.
            RectF old = brick.Bounds;

            // Create a new rectangle using
            // the horizontal scaling factor.
            brick.Bounds = new RectF(
                old.X * scaleX,
                old.Y,
                old.Width * scaleX,
                old.Height);
        }
    }
    // ============================================================
    // SECTION 48: AUDIO SYSTEM
    // ============================================================

    /// <summary>
    /// Manages sound effects and background music.
    ///
    /// The audio manager provides cross-platform playback
    /// for Windows and Android.
    ///
    /// Audio players are stored in memory so that the game
    /// does not need to reload every sound during gameplay.
    /// </summary>
    private readonly IAudioManager audioManager = AudioManager.Current;

    /// <summary>
    /// Stores the audio players for individual sound effects.
    ///
    /// Each sound is identified by its filename.
    /// </summary>
    private readonly Dictionary<string, IAudioPlayer> soundPlayers = new();

    /// <summary>
    /// Stores the player responsible for background music.
    /// </summary>
    private IAudioPlayer? backgroundMusic;

    /// <summary>
    /// Determines whether sound effects are enabled.
    ///
    /// This value should also be included in GameSaveData
    /// so that the player's preference is remembered.
    /// </summary>
    private bool soundEnabled = true;

    /// <summary>
    /// Determines whether background music is enabled.
    /// </summary>
    private bool musicEnabled = true;

    /// <summary>
    /// Loads the audio files from the application package.
    ///
    /// Missing or invalid audio files are handled gracefully
    /// so that the game can continue running without sound.
    /// </summary>
    private async Task LoadAudioAsync()
    {
        string[] soundFiles =
        {
        "bounce.wav",
        "wall.wav",
        "brick.wav",
        "life.wav",
        "gameover.wav",
        "win.wav",
        "powerup.wav"
    };

        foreach (string filename in soundFiles)
        {
            try
            {
                // Open the audio file included in the app package.
                Stream stream =
                    await FileSystem.OpenAppPackageFileAsync(filename);

                // Create an audio player for this sound.
                IAudioPlayer player = audioManager.CreatePlayer(stream);

                // Store the player for later playback.
                soundPlayers[filename] = player;
            }
            catch (Exception)
            {
                // If an audio file is missing or invalid,
                // the game continues without that sound.
                System.Diagnostics.Debug.WriteLine(
                    $"Could not load sound: {filename}");
            }
        }

        try
        {
            // Load the background music.
            Stream musicStream =
                await FileSystem.OpenAppPackageFileAsync("background.mp3");

            // Create the music player.
            backgroundMusic = audioManager.CreatePlayer(musicStream);

            // Repeat the music continuously.
            backgroundMusic.Loop = true;

            // Set background music to 30% volume.
            backgroundMusic.Volume = 0.3;
        }
        catch (Exception)
        {
            // The game remains playable without music.
            System.Diagnostics.Debug.WriteLine(
                "Background music could not be loaded.");
        }
    }

    /// <summary>
    /// Plays a sound effect when a game event occurs.
    ///
    /// The sound will only play if sound effects are enabled.
    ///
    /// Examples:
    /// PlaySound("bounce.wav");
    /// PlaySound("brick.wav");
    /// </summary>
    private void PlaySound(string filename)
    {
        // Do not play sounds when effects are disabled.
        if (!soundEnabled)
            return;

        // Find the requested sound.
        if (!soundPlayers.TryGetValue(filename, out IAudioPlayer? player))
            return;

        try
        {
            // Restart the sound from the beginning.
            player.Stop();

            // Play the selected sound effect.
            player.Play();
        }
        catch (Exception)
        {
            // Audio errors must not interrupt gameplay.
        }
    }

    /// <summary>
    /// Starts the background music.
    ///
    /// Music is played only when enabled.
    /// </summary>
    private void StartBackgroundMusic()
    {
        if (!musicEnabled || backgroundMusic == null)
            return;

        try
        {
            // Avoid starting the same music twice.
            if (!backgroundMusic.IsPlaying)
            {
                backgroundMusic.Play();
            }
        }
        catch (Exception)
        {
            // Ignore playback errors.
        }
    }

    /// <summary>
    /// Pauses background music when the game is paused.
    /// </summary>
    private void PauseBackgroundMusic()
    {
        try
        {
            backgroundMusic?.Pause();
        }
        catch (Exception)
        {
            // Ignore audio errors.
        }
    }

    /// <summary>
    /// Stops background music when the game ends.
    /// </summary>
    private void StopBackgroundMusic()
    {
        try
        {
            backgroundMusic?.Stop();
        }
        catch (Exception)
        {
            // Ignore audio errors.
        }
    }
    // ============================================================
    // SOUND EFFECTS SETTINGS
    // ============================================================

    /// <summary>
    /// Handles changes to the Sound Effects switch.
    ///
    /// This method is automatically called whenever
    /// the player enables or disables sound effects.
    ///
    /// The method performs four operations:
    ///
    /// 1. Checks whether settings are currently loading.
    /// 2. Updates the soundEnabled variable.
    /// 3. Updates the SoundEnabled property in GameSaveData.
    /// 4. Saves the new preference to the JSON file.
    ///
    /// The loadingSettings flag prevents unnecessary
    /// saving when previously stored settings are restored.
    ///
    /// This ensures that the player's selected sound
    /// preference is remembered after restarting the app.
    /// </summary>
    private async void SoundSwitch_Toggled(
        object sender,
        ToggledEventArgs e)
    {
        // STEP 1:
        // Check whether the application is currently
        // restoring previously saved settings.
        //
        // If loadingSettings is true, the event must
        // not overwrite the saved values.
        if (loadingSettings)
            return;

        // STEP 2:
        // Read the new value of the Sound Effects switch.
        //
        // e.Value is true when the switch is enabled
        // and false when the switch is disabled.
        soundEnabled = e.Value;

        // STEP 3:
        // Update the persistent save data.
        //
        // This is important because SaveGameAsync()
        // serializes GameSaveData rather than local variables.
        saveData.SoundEnabled = soundEnabled;

        // STEP 4:
        // Save the updated setting asynchronously.
        //
        // await ensures that this operation completes
        // without unnecessarily blocking the user interface.
        await SaveGameAsync();
    }
    // ============================================================
    // BACKGROUND MUSIC SETTINGS
    // ============================================================

    /// <summary>
    /// Handles changes to the Background Music switch.
    ///
    /// This method allows the player to enable
    /// or disable background music independently
    /// of gameplay sound effects.
    ///
    /// When music is enabled:
    /// Background music starts if the game is playing.
    ///
    /// When music is disabled:
    /// Background music is paused.
    ///
    /// The selected preference is stored in GameSaveData
    /// and saved to the JSON file.
    ///
    /// The preference is restored when the app restarts.
    /// </summary>
    private async void MusicSwitch_Toggled(
        object sender,
        ToggledEventArgs e)
    {
        // STEP 1:
        // Ignore switch events triggered while
        // previously saved settings are being restored.
        if (loadingSettings)
            return;

        // STEP 2:
        // Read the new value of the music switch.
        musicEnabled = e.Value;

        // STEP 3:
        // Update the saved music preference.
        //
        // This ensures that the JSON file contains
        // the latest value selected by the player.
        saveData.MusicEnabled = musicEnabled;

        // STEP 4:
        // Check whether music should start playing.
        //
        // Music should only start if:
        //
        // 1. The player enabled background music.
        // 2. The game is currently in the Playing state.
        if (musicEnabled && gameState == GameState.Playing)
        {
            // Start or resume background music.
            StartBackgroundMusic();
        }
        else
        {
            // Pause background music when disabled
            // or when gameplay is not active.
            PauseBackgroundMusic();
        }

        // STEP 5:
        // Save the updated preference to JSON.
        await SaveGameAsync();
    }
}
