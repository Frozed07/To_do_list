-- Схема базы данных TodoList.
-- Приложение создаёт её автоматически при первом запуске (DbInitializer),
-- этот файл нужен для ручной установки или просмотра структуры.

CREATE DATABASE IF NOT EXISTS `todo_list`
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE `todo_list`;

CREATE TABLE IF NOT EXISTS `users` (
    `user_id` INT NOT NULL AUTO_INCREMENT,
    `login` VARCHAR(50) NOT NULL,
    `password_hash` VARCHAR(255) NOT NULL,
    `created_at` DATETIME NOT NULL,
    PRIMARY KEY (`user_id`),
    UNIQUE KEY `ux_users_login` (`login`)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS `tasks` (
    `task_id` INT NOT NULL AUTO_INCREMENT,
    `user_id` INT NOT NULL,
    `title` VARCHAR(200) NOT NULL,
    `description` VARCHAR(1000) NOT NULL DEFAULT '',
    `is_done` TINYINT(1) NOT NULL DEFAULT 0,
    `created_at` DATETIME NOT NULL,
    PRIMARY KEY (`task_id`),
    KEY `ix_tasks_user` (`user_id`),
    CONSTRAINT `fk_tasks_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`) ON DELETE CASCADE
) ENGINE=InnoDB;
