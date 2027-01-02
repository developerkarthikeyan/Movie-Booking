SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRAN;
UPDATE Shows SET ShowDate = DATEADD(day,1,ShowDate);
INSERT INTO Seats (ScreenId,SeatNumber)
SELECT s.ScreenId, CONCAT(r.r,n.n) FROM Screens s
CROSS JOIN (VALUES ('A'),('B')) r(r)
CROSS JOIN (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10)) n(n)
ORDER BY s.ScreenId, r.r, n.n;
INSERT INTO SeatBooks (ShowId,SeatId,IsBooked)
SELECT sh.ShowId, st.SeatId, 0 FROM Shows sh JOIN Seats st ON st.ScreenId=sh.ScreenId;
INSERT INTO ShowSeatPrices (ShowId,SeatId,SeatPrice)
SELECT sh.ShowId, st.SeatId, IIF(LEFT(st.SeatNumber,1)='A',150,190) FROM Shows sh JOIN Seats st ON st.ScreenId=sh.ScreenId;
SET IDENTITY_INSERT Actors ON;
INSERT INTO Actors (ActorId,ActorName,ActorImage,actorAge) VALUES
(1,'Ranveer Singh','https://example.com/actors/1.jpg',41),
(2,'Robert Downey Jr.','https://example.com/actors/2.jpg',61),
(3,'Scarlett Johansson','https://example.com/actors/3.jpg',42),
(4,'Vijay','https://example.com/actors/4.jpg',52),
(5,'Trisha','https://example.com/actors/5.jpg',43),
(6,'Dhanush','https://example.com/actors/6.jpg',43),
(7,'Kajal Aggarwal','https://example.com/actors/7.jpg',41);
SET IDENTITY_INSERT Actors OFF;
INSERT INTO MovieActors (MovieId,ActorId) VALUES (1,1),(2,2),(2,3),(3,4),(3,5),(4,6),(4,7);
COMMIT;
