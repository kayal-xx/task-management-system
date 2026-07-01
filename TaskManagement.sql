CREATE DATABASE TaskMmanagementdb
GO 

USE TaskMmanagementdb
GO

CREATE TABLE Users(
UserID INT IDENTITY (1,1) PRIMARY KEY,
UserName NVARCHAR(100) NOT NULL,
Email NVARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE Tasks(
TaskID INT IDENTITY (1,1) PRIMARY KEY,
Title NVARCHAR(200) NOT NULL,
Description NVARCHAR(500) NULL,
Status NVARCHAR(20) NOT NULL DEFAULT 'ToDo',
CreatedDate DATETIME NOT NULL DEFAULT GETDATE(),
UserID INT NOT NULL,
CONSTRAINT FK_Tasks_Users FOREIGN KEY (UserID)
	REFERENCES Users(UserID),
CONSTRAINT CK_Tasks_Status CHECK (Status IN ('Todo', 'In Progress', 'Done'))

);

INSERT INTO Users (UserName, Email)
VALUES
('Abdul Baasith', 'abdul@gmail.com'),
('Rama sami', 'Ramasami@gmail.com'),
('Victor', 'Victor@gmail.com');

INSERT INTO Tasks (Title, Description, Status, UserID)
VALUES
('Create database', 'Create Users and Tasks tables', 'Done', 1),
('Build user API', 'Create user endpoints', 'In Progress', 1),
('Create frontend', 'Build HTML pages', 'Todo', 2),
('Test API', 'Use Postman to test endpoints', 'Todo', 3);






SELECT * FROM Users;
SELECT * FROM Tasks;

sp_helpconstraint Tasks