#include <iostream>
#include <vector>
#include <raylib.h>

using namespace std;

const int SCREEN_WIDTH = 800;
const int SCREEN_HEIGHT = 600;
const int MAX_MISSILES = 50;
const int MAX_ENEMIES = 10;
const int MAX_ENEMY_BULLETS = 15;

class Missile {
public:
    Vector2 position;
    Vector2 velocity;
    bool active;

    Missile() : position({0, 0}), velocity({0, 0}), active(false) {}

    void update() {
        if (active) {
            position.y += velocity.y;
            if (position.y < 0) active = false;
        }
    }

    void draw() const {
        if (active) DrawCircleV(position, 5, RED);
    }
};

class Enemy {
public:
    Vector2 position;
    Vector2 velocity;
    bool active;

    Enemy() : position({0, 0}), velocity({0, 0}), active(true) {}

    void reset() {
        position = {static_cast<float>(GetRandomValue(0, SCREEN_WIDTH)), static_cast<float>(GetRandomValue(-600, -50))};
        velocity = {0, static_cast<float>(GetRandomValue(2, 4))};
        active = true;
    }

    void update() {
        if (active) {
            position.y += velocity.y;
            if (position.y > SCREEN_HEIGHT) reset();
        }
    }

    void draw() const {
        if (active) DrawCircleV(position, 20, GREEN);
    }
};

class EnemyBullet {
public:
    Vector2 position;
    Vector2 velocity;
    bool active;

    EnemyBullet() : position({0, 0}), velocity({0, 0}), active(false) {}

    void update() {
        if (active) {
            position.y += velocity.y;
            if (position.y > SCREEN_HEIGHT) active = false;
        }
    }

    void draw() const {
        if (active) DrawCircleV(position, 5, YELLOW);
    }
};

class Game {
private:
    Vector2 jetPosition;
    float jetSpeed;
    vector<Missile> missiles;
    vector<Enemy> enemies;
    vector<EnemyBullet> enemyBullets;
    int score;
    bool gameOver;
    int enemyBulletCooldown;

public:
    Game() : jetPosition({SCREEN_WIDTH / 2.0f, SCREEN_HEIGHT - 80}), jetSpeed(5.0f), score(0), gameOver(false), enemyBulletCooldown(30) {
        missiles.resize(MAX_MISSILES);
        enemies.resize(MAX_ENEMIES);
        enemyBullets.resize(MAX_ENEMY_BULLETS);

        for (auto &enemy : enemies) {
            enemy.reset();
        }
    }

    void handleInput() {
        if (IsKeyDown(KEY_LEFT) && jetPosition.x > 0) jetPosition.x -= jetSpeed;
        if (IsKeyDown(KEY_RIGHT) && jetPosition.x < SCREEN_WIDTH - 50) jetPosition.x += jetSpeed;
        if (IsKeyDown(KEY_UP) && jetPosition.y > 0) jetPosition.y -= jetSpeed;
        if (IsKeyDown(KEY_DOWN) && jetPosition.y < SCREEN_HEIGHT - 50) jetPosition.y += jetSpeed;

        if (IsKeyPressed(KEY_SPACE)) {
            for (auto &missile : missiles) {
                if (!missile.active) {
                    missile.position = {jetPosition.x + 20, jetPosition.y};
                    missile.velocity = {0, -8};
                    missile.active = true;
                    break;
                }
            }
        }
    }

    void updateGame() {
        if (!gameOver) {
            for (auto &missile : missiles) missile.update();
            for (auto &enemy : enemies) enemy.update();
            for (auto &bullet : enemyBullets) bullet.update();

            handleEnemyBullets();
            checkCollisions();

            if (enemyBulletCooldown > 0) enemyBulletCooldown--;
            else enemyBulletCooldown = 30;
        }
    }

    void handleEnemyBullets() {
        if (enemyBulletCooldown == 0 && GetRandomValue(0, 100) < 10) {
            for (const auto &enemy : enemies) {
                if (enemy.active) {
                    for (auto &bullet : enemyBullets) {
                        if (!bullet.active) {
                            bullet.position = enemy.position;
                            bullet.velocity = {0, 5};
                            bullet.active = true;
                            break;
                        }
                    }
                }
            }
        }
    }

    void checkCollisions() {
        for (auto &missile : missiles) {
            if (missile.active) {
                for (auto &enemy : enemies) {
                    if (enemy.active && CheckCollisionCircleRec(missile.position, 5, Rectangle{enemy.position.x - 20, enemy.position.y - 20, 40, 40})) {
                        missile.active = false;
                        enemy.reset();
                        score += 10;
                    }
                }
            }
        }

        for (auto &bullet : enemyBullets) {
            if (bullet.active && CheckCollisionCircleRec(bullet.position, 5, Rectangle{jetPosition.x, jetPosition.y, 50, 50})) {
                gameOver = true;
            }
        }
    }

    void draw() const {
        BeginDrawing();
        ClearBackground(DARKGRAY);

        if (!gameOver) {
            DrawRectangle(jetPosition.x, jetPosition.y, 50, 50, BLUE);

            for (const auto &missile : missiles) missile.draw();
            for (const auto &enemy : enemies) enemy.draw();
            for (const auto &bullet : enemyBullets) bullet.draw();

            DrawText(TextFormat("Score: %d", score), 10, 10, 20, WHITE);
        } else {
            DrawText("GAME OVER", SCREEN_WIDTH / 2 - 100, SCREEN_HEIGHT / 2 - 20, 40, RED);
            DrawText(TextFormat("Final Score: %d", score), SCREEN_WIDTH / 2 - 100, SCREEN_HEIGHT / 2 + 20, 20, WHITE);
            DrawText("Press R to Restart", SCREEN_WIDTH / 2 - 100, SCREEN_HEIGHT / 2 + 50, 20, WHITE);
        }

        EndDrawing();
    }

    void resetGame() {
        score = 0;
        gameOver = false;
        jetPosition = {SCREEN_WIDTH / 2.0f, SCREEN_HEIGHT - 80};

        for (auto &enemy : enemies) enemy.reset();
        for (auto &missile : missiles) missile.active = false;
        for (auto &bullet : enemyBullets) bullet.active = false;
    }

    void run() {
        InitWindow(SCREEN_WIDTH, SCREEN_HEIGHT, "Fighter Jet Game - Unlimited Firepower");
        SetTargetFPS(60);

        while (!WindowShouldClose()) {
            if (gameOver && IsKeyPressed(KEY_R)) resetGame();

            handleInput();
            updateGame();
            draw();
        }

        CloseWindow();
    }
};

int main() {
    Game game;
    game.run();

    return 0;
}
