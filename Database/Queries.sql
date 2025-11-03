-- 1. Top 5 most borrowed books
select top 5 b.BookId,b.Title,b.Title, b.Author, b.ISBN, COUNT(br.BorrowId) as BorrowCount from Books b
left join BorrowRecords as br on br.BookId=b.BookId
Group by b.BookId, b.Title, b.Author, b.ISBN
ORDER BY BorrowCount DESC;

-- 2. Members who borrowed >3 books in the last 30 days
select m.MemberId, m.Name, m.Email, COUNT(br.BorrowId) AS BorrowCount
FROM Members m
JOIN BorrowRecords br ON m.MemberId = br.MemberId
WHERE br.BorrowDate >= DATEADD(DAY, -30, GETDATE())
GROUP BY m.MemberId, m.Name, m.Email
HAVING COUNT(br.BorrowId) > 3;

-- 3. Execute stored procedure
EXEC dbo.usp_GetOverdueBooks;


-- 4. Books currently borrowed by a member (example MemberId = 1)
DECLARE @MemberId INT = 1;
SELECT br.BorrowId, b.BookId, b.Title, b.Author, br.BorrowDate
FROM BorrowRecords br
JOIN Books b ON br.BookId = b.BookId
WHERE br.MemberId = @MemberId AND br.IsReturned = 0;
