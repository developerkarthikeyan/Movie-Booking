SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRAN;

SET IDENTITY_INSERT Users ON;
INSERT INTO Users (UserId,UserName,Email,Password) VALUES
(1,'testuser','testuser@example.com','Dummy@123'),
(2,'priya','priya@example.com','Dummy@123'),
(3,'arun','arun@example.com','Dummy@123');
SET IDENTITY_INSERT Users OFF;

SET IDENTITY_INSERT Locations ON;
INSERT INTO Locations (LocationId,LocationName) VALUES (1,'Chennai'),(2,'Salem'),(3,'Coimbatore');
SET IDENTITY_INSERT Locations OFF;

SET IDENTITY_INSERT Movies ON;
INSERT INTO Movies (MovieId,MovieName,Language,MoviePoster,genre,length) VALUES
(1,'The Last Signal','Tamil','https://example.com/posters/1.jpg','Thriller','2h 15m'),
(2,'Monsoon Road','Tamil','https://example.com/posters/2.jpg','Drama','2h 30m'),
(3,'Orbit Nine','English','https://example.com/posters/3.jpg','Sci-Fi','2h 05m');
SET IDENTITY_INSERT Movies OFF;

SET IDENTITY_INSERT Actors ON;
INSERT INTO Actors (ActorId,ActorName,ActorImage,actorAge) VALUES
(1,'Karan Vel','https://example.com/actors/1.jpg',32),
(2,'Meera Nair','https://example.com/actors/2.jpg',28),
(3,'David Cole','https://example.com/actors/3.jpg',41),
(4,'Anita Rao','https://example.com/actors/4.jpg',35);
SET IDENTITY_INSERT Actors OFF;

SET IDENTITY_INSERT Theatres ON;
INSERT INTO Theatres (TheaterId,TheaterName,LocationId,LocationsLocationId) VALUES
(1,'Galaxy Cinemas',1,1),(2,'Royal Screens',2,2),(3,'City Multiplex',3,3);
SET IDENTITY_INSERT Theatres OFF;

SET IDENTITY_INSERT Screens ON;
INSERT INTO Screens (ScreenId,ScreenName,TheaterId) VALUES
(1,'Screen 1',1),(2,'Screen 2',1),(3,'Screen 1',2),(4,'Screen 2',2),(5,'Screen 1',3),(6,'Screen 2',3);
SET IDENTITY_INSERT Screens OFF;

INSERT INTO Seats (ScreenId,SeatNumber)
SELECT s.ScreenId, CONCAT('A',n.n) FROM Screens s
CROSS JOIN (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10)) n(n)
ORDER BY s.ScreenId, n.n;

INSERT INTO MovieActors (MovieId,ActorId) VALUES (1,1),(1,2),(2,2),(2,4),(3,3),(3,4);

INSERT INTO MovieLoactions (MovieId,LocationId,LocationsLocationId) VALUES
(1,1,1),(1,2,2),(2,2,2),(2,3,3),(3,1,1),(3,3,3);

SET IDENTITY_INSERT Shows ON;
INSERT INTO Shows (ShowId,MovieId,ScreenId,ShowDate) VALUES
(1,1,1,'2027-01-02T10:00:00'),(2,3,2,'2027-01-02T14:00:00'),
(3,1,3,'2027-01-02T18:00:00'),(4,2,4,'2027-01-03T10:00:00'),
(5,2,5,'2027-01-03T14:00:00'),(6,3,6,'2027-01-03T18:00:00');
SET IDENTITY_INSERT Shows OFF;

INSERT INTO SeatBooks (ShowId,SeatId,IsBooked)
SELECT sh.ShowId, st.SeatId, 0 FROM Shows sh
JOIN Seats st ON st.ScreenId = sh.ScreenId
ORDER BY sh.ShowId, st.SeatId;

COMMIT;

SELECT t.name, SUM(p.rows) AS cnt FROM sys.tables t
JOIN sys.partitions p ON p.object_id=t.object_id AND p.index_id IN (0,1)
GROUP BY t.name ORDER BY t.name;
