-- database.sql
CREATE DATABASE IF NOT EXISTS SafeVault;

USE SafeVault;

CREATE TABLE Users (
    UserID INT PRIMARY KEY AUTO_INCREMENT,
    Username VARCHAR(100) NOT NULL UNIQUE,
    Email VARCHAR(100) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Role VARCHAR(20) NOT NULL DEFAULT 'User',
    CONSTRAINT CK_Users_Role
        CHECK (Role IN ('Admin', 'User'))
);