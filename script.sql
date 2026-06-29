CREATE DATABASE IF NOT EXISTS UserAuthDB;
USE UserAuthDB;

CREATE TABLE Users (
    id INT PRIMARY KEY AUTO_INCREMENT,
    login VARCHAR(50) UNIQUE NOT NULL,
    password VARCHAR(50) NOT NULL,
    role VARCHAR(20) NOT NULL DEFAULT 'client',
    is_blocked BOOLEAN DEFAULT FALSE,
    failed_attempts INT DEFAULT 0
);

-- Тестовые пользователи
INSERT INTO Users (login, password, role) VALUES ('admin', 'admin123', 'admin');
INSERT INTO Users (login, password, role) VALUES ('client1', 'client123', 'client');