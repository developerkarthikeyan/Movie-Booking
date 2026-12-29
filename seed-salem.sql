SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRAN;

DELETE FROM UserSeatBooks;
DELETE FROM BookingDetails;
DELETE FROM SeatBooks;
DELETE FROM Shows;
DELETE FROM Seats;
DELETE FROM Screens;
DELETE FROM Theatres;
DELETE FROM MovieLoactions;
DELETE FROM MovieActors;
DELETE FROM Movies;
DELETE FROM Actors;
DELETE FROM Locations;
DELETE FROM Users;

SET IDENTITY_INSERT Users ON;
INSERT INTO Users (UserId,UserName,Email,Password) VALUES
(1,'testuser','testuser@example.com','Dummy@123'),
(2,'priya','priya@example.com','Dummy@123'),
(3,'arun','arun@example.com','Dummy@123');
SET IDENTITY_INSERT Users OFF;

SET IDENTITY_INSERT Locations ON;
INSERT INTO Locations (LocationId,LocationName) VALUES
(1,'Salem'),(2,'Chennai'),(3,'Coimbatore'),(4,'Bengaluru');
SET IDENTITY_INSERT Locations OFF;

SET IDENTITY_INSERT Movies ON;
INSERT INTO Movies (MovieId,MovieName,Language,MoviePoster,genre,length) VALUES
(1,'Dhurandhar','Hindi','https://example.com/posters/1.jpg','Action Thriller','3h 34m'),
(2,'Avengers','English','https://example.com/posters/2.jpg','Superhero','2h 23m'),
(3,'Leo','Tamil','https://example.com/posters/3.jpg','Action Thriller','2h 44m'),
(4,'Maari','Tamil','https://example.com/posters/4.jpg','Action Comedy','2h 18m');
SET IDENTITY_INSERT Movies OFF;

SET IDENTITY_INSERT Theatres ON;
INSERT INTO Theatres (TheaterId,TheaterName,LocationId) VALUES
(1,'Rox',1),(2,'SPR',1),(3,'AASCAR',1);
SET IDENTITY_INSERT Theatres OFF;

SET IDENTITY_INSERT Screens ON;
INSERT INTO Screens (ScreenId,ScreenName,TheaterId) VALUES
(1,'Screen 1',1),(2,'Screen 2',1),(3,'Screen 3',1),(4,'Screen 4',1),
(5,'Screen 1',2),(6,'Screen 2',2),(7,'Screen 3',2),
(8,'Screen 1',3),(9,'Screen 2',3),(10,'Screen 3',3);
SET IDENTITY_INSERT Screens OFF;

INSERT INTO MovieLoactions (MovieId,LocationId) VALUES
(1,1),(2,1),(3,1),(4,1);

SET IDENTITY_INSERT Shows ON;
INSERT INTO Shows (ShowId,MovieId,ScreenId,ShowDate)
SELECT ROW_NUMBER() OVER (ORDER BY s.ScreenId, t.ShowTime), s.MovieId, s.ScreenId, t.ShowTime
FROM (VALUES (1,1),(2,2),(3,3),(4,4),(5,1),(6,3),(7,4),(8,2),(9,3),(10,1)) s(ScreenId,MovieId)
CROSS JOIN (VALUES (CAST('2027-01-02T10:00:00' AS datetime2)),('2027-01-02T14:00:00'),('2027-01-02T18:00:00')) t(ShowTime);
SET IDENTITY_INSERT Shows OFF;

COMMIT;
