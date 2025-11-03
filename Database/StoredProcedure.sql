Create Procedure usp_GetOverdueBooks
as
begin
	
	set nocount on;

	select
	b.BookId,
	b.Title,
	b.ISBN,
	m.MemberId,
	m.Name,
	m.Email,
	m.Phone,
	DATEADD(DAY, 14, br.BorrowDate) AS DueDate,
    DATEDIFF(DAY, DATEADD(DAY, 14, br.BorrowDate), GETDATE()) AS DaysOverdue
	from BorrowRecords as br 
	left join members m on m.MemberId=br.MemberId
	left join Books b on b.BookId=br.BookId
	where  br.IsReturned = 0
    AND DATEADD(DAY, 14, br.BorrowDate) < GETDATE()
    ORDER BY DaysOverdue DESC, br.BorrowDate;
end
