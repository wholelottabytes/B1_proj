using ClosedXML.Excel;
using SecondTask.Models;

namespace SecondTask.Services
{
    public class ExcelParserService
    {
        public List<AccountRecord> ParseAccounts(string filePath, int uploadedFileId)
        {
            var accounts = new List<AccountRecord>();

            using var workbook = new XLWorkbook(filePath);
            var ws = workbook.Worksheet(1);

            foreach (var row in ws.RowsUsed().Skip(9)) // данные с 10-й строки
            {
                if (row.Cell(1).IsEmpty()) continue; // пропускаем пустые строки

                accounts.Add(new AccountRecord
                {
                    UploadedFileId = uploadedFileId,
                    AccountNumber = row.Cell(1).GetValue<string>(),
                    IncomingActive = ParseDecimal(row.Cell(2)),
                    IncomingPassive = ParseDecimal(row.Cell(3)),
                    TurnoverDebit = ParseDecimal(row.Cell(4)),
                    TurnoverCredit = ParseDecimal(row.Cell(5)),
                    OutgoingActive = ParseDecimal(row.Cell(6)),
                    OutgoingPassive = ParseDecimal(row.Cell(7))
                });
            }

            return accounts;
        }

        private decimal ParseDecimal(IXLCell cell)
        {
            if (decimal.TryParse(cell.GetValue<string>(), out var value))
                return value;
            return 0; // если пусто или текст — ставим 0
        }
    }
}