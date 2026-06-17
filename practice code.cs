#include "raylib.h"

#define SCREEN_WIDTH 800
#define SCREEN_HEIGHT 600
#define MAX_MISSILES 50
#define MAX_ENEMIES 10
#define MAX_ENEMY_BULLETS 15

typedef struct Missile {
    Vector2 position;
    Vector2 velocity;
    bool active;
} Missile;

typedef struct Enemy {
    Vector2 position;
    Vector2 velocity;
    bool active;
} Enemy;

typedef struct EnemyBullet {
    Vector2 position;
    Vector2 velocity;
    bool active;
} EnemyBullet;

int main() {
    
    InitWindow(SCREEN_WIDTH, SCREEN_HEIGHT, "Fighter Jet Game - Unlimited Firepower");


    Vector2 jetPosition = {SCREEN_WIDTH / 2.0f, SCREEN_HEIGHT - 80};
    float jetSpeed = 5.0f;


    Missile missiles[MAX_MISSILES] = {0};

    
    Enemy enemies[MAX_ENEMIES] = {0};
    for (int i = 0; i < MAX_ENEMIES; i++) {
        enemies[i].position = (Vector2){GetRandomValue(0, SCREEN_WIDTH), GetRandomValue(-600, -50)};
        enemies[i].velocity = (Vector2){0, GetRandomValue(2, 4)};
        enemies[i].active = true;
    }

    
    EnemyBullet enemyBullets[MAX_ENEMY_BULLETS] = {0};
    int enemyBulletCooldown = 0;

    
    int score = 0;
    bool gameOver = false;

    SetTargetFPS(60);

    while (!WindowShouldClose()) {
        if (!gameOver) {
            
            if (IsKeyDown(KEY_LEFT) && jetPosition.x > 0) jetPosition.x -= jetSpeed;
            if (IsKeyDown(KEY_RIGHT) && jetPosition.x < SCREEN_WIDTH - 50) jetPosition.x += jetSpeed;
            if (IsKeyDown(KEY_UP) && jetPosition.y > 0) jetPosition.y -= jetSpeed;
            if (IsKeyDown(KEY_DOWN) && jetPosition.y < SCREEN_HEIGHT - 50) jetPosition.y += jetSpeed;

            
            if (IsKeyPressed(KEY_SPACE)) {
                for (int i = 0; i < MAX_MISSILES; i++) 
                {
                    if (!missiles[i].active) { 
                        missiles[i].position = (Vector2){jetPosition.x + 20, jetPosition.y};
                        missiles[i].velocity = (Vector2){0, -8};
                        missiles[i].active = true;
                        break;
                    }
                }
            }

           
            for (int i = 0; i < MAX_MISSILES; i++) {
                if (missiles[i].active) {
                    missiles[i].position.y += missiles[i].velocity.y;

                    if (missiles[i].position.y < 0) {
                        missiles[i].active = false; 
                    }
                }
            }

            
            for (int i = 0; i < MAX_ENEMIES; i++) {
                if (enemies[i].active) {
                    enemies[i].position.y += enemies[i].velocity.y;

                    if (enemies[i].position.y > SCREEN_HEIGHT) {
                        enemies[i].position = (Vector2){GetRandomValue(0, SCREEN_WIDTH), GetRandomValue(-600, -50)};
                    }

                    
                    if (enemyBulletCooldown == 0 && GetRandomValue(0, 100) < 10) {
                        for (int j = 0; j < MAX_ENEMY_BULLETS; j++) {
                            if (!enemyBullets[j].active) {
                                enemyBullets[j].position = enemies[i].position;
                                enemyBullets[j].velocity = (Vector2){0, 5};
                                enemyBullets[j].active = true;
                                break;
                            }
                        }
                    }
                }
            }

            
            for (int i = 0; i < MAX_ENEMY_BULLETS; i++) {
                if (enemyBullets[i].active) {
                    enemyBullets[i].position.y += enemyBullets[i].velocity.y;

                    if (enemyBullets[i].position.y > SCREEN_HEIGHT) {
                        enemyBullets[i].active = false;
                    }

                   
                    if (CheckCollisionCircleRec(enemyBullets[i].position, 5, (Rectangle){jetPosition.x, jetPosition.y, 50, 50})) {
                        gameOver = true;
                    }
                }
            }

            
            for (int i = 0; i < MAX_MISSILES; i++) {
                if (missiles[i].active) {
                    for (int j = 0; j < MAX_ENEMIES; j++) {
                        if (enemies[j].active) {
                            if (CheckCollisionCircleRec(missiles[i].position, 5, (Rectangle){enemies[j].position.x - 20, enemies[j].position.y - 20, 40, 40})) {
                                missiles[i].active = false;
                                enemies[j].active = false;

                                enemies[j].position = (Vector2){GetRandomValue(0, SCREEN_WIDTH), GetRandomValue(-600, -50)};
                                enemies[j].active = true;

                                score += 10;
                            }
                        }
                    }
                }
            }

           
            if (enemyBulletCooldown > 0) {
                enemyBulletCooldown--;
            } else {
                enemyBulletCooldown = 30; 
            }
        }

      
        BeginDrawing();
        ClearBackground(DARKGRAY);

        if (!gameOver) {
            
            DrawRectangle(jetPosition.x, jetPosition.y, 50, 50, BLUE);

        
            for (int i = 0; i < MAX_MISSILES; i++) {
                if (missiles[i].active) {
                    DrawCircleV(missiles[i].position, 5, RED);
                }
            }

            for (int i = 0; i < MAX_ENEMIES; i++) {
                if (enemies[i].active) {
                    DrawCircleV(enemies[i].position, 20, GREEN);
                }
            }

           
            for (int i = 0; i < MAX_ENEMY_BULLETS; i++) {
                if (enemyBullets[i].active) {
                    DrawCircleV(enemyBullets[i].position, 5, YELLOW);
                }
            }

            DrawText(TextFormat("Score: %d", score), 10, 10, 20, WHITE);
        } else {
            DrawText("GAME OVER", SCREEN_WIDTH / 2 - 100, SCREEN_HEIGHT / 2 - 20, 40, RED);
            DrawText(TextFormat("Final Score: %d", score), SCREEN_WIDTH / 2 - 100, SCREEN_HEIGHT / 2 + 20, 20, WHITE);
            DrawText("Press R to Restart", SCREEN_WIDTH / 2 - 100, SCREEN_HEIGHT / 2 + 50, 20, WHITE);

            
            if (IsKeyPressed(KEY_R)) {
                score = 0;
                gameOver = false;
                jetPosition = (Vector2){SCREEN_WIDTH / 2.0f, SCREEN_HEIGHT - 80};

                for (int i = 0; i < MAX_ENEMIES; i++) {
                    enemies[i].position = (Vector2){GetRandomValue(0, SCREEN_WIDTH), GetRandomValue(-600, -50)};
                    enemies[i].active = true;
                }

                for (int i = 0; i < MAX_MISSILES; i++) {
                    missiles[i].active = false;
                }

                for (int i = 0; i < MAX_ENEMY_BULLETS; i++) {
                    enemyBullets[i].active = false;
                }
            }
        }

        EndDrawing();
    }

    CloseWindow();

    return 0;
}
