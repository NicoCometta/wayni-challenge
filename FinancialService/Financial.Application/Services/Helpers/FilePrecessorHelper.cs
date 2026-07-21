using Financial.Domain.Entities;
using Microsoft.AspNetCore.Http;
using System.Globalization;

namespace Financial.Application.Services.Helpers
{
    public static class FileProcessorHelper
    {
        public static async Task<List<Debtor>> ProcesarArchivoAsync(IFormFile archivo)
        {
            var deudores = new List<Debtor>();

            using var stream = archivo.OpenReadStream();
            using var reader = new StreamReader(stream);

            string? line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var deudor = ParseLine(line);
                deudores.Add(deudor);
            }

            return deudores;
        }

        private static Debtor ParseLine(string line)
        {
            var financialEntity = line.Substring(0, 5).Trim();
            var date = line.Substring(5, 6).Trim();
            var idType = line.Substring(11, 2).Trim();
            var cuil = line.Substring(13, 11).Trim();
            var activityCode = line.Substring(24, 3).Trim();
            var situationCode = line.Substring(27, 2).Trim();
            var amount = line.Substring(29, 12).Trim();

            // el resto son bloques de 10 caracteres con números
            //var valores = new List<decimal>();
            //int start = 20;
            //while (start < line.Length)
            //{
            //    var raw = line.Substring(start, Math.Min(10, line.Length - start)).Trim();
            //    if (!string.IsNullOrEmpty(raw) && raw != ",0")
            //    {
            //        if (decimal.TryParse(raw.Replace(",", "."),
            //                             NumberStyles.Any,
            //                             CultureInfo.InvariantCulture,
            //                             out var val))
            //        {
            //            valores.Add(val);
            //        }
            //    }
            //    start += 11; // ancho + espacio
            //}

            return new Debtor
            {
                FinancialEntity = financialEntity,
                Date = DateTime.ParseExact(date, "yyyyMM", null),
                Cuil = cuil,
                SituationCode = situationCode,
                Amount = decimal.Parse(amount.Replace(",", "."), NumberStyles.Any, CultureInfo.InvariantCulture)
            };
        }

        /*
        private async Task<IEnumerable<Debtor>> GetDebtorFromFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty or null", nameof(file));

            var result = new List<Debtor>();

            using (var stream = file.OpenReadStream())
            using (var reader = new StreamReader(stream))
            {
                string? line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    // Aquí parseás la línea según posiciones fijas
                    var registro = new Debtor
                    {
                        FinancialEntity = line.Substring(0, 5).Trim(),
                        Cuil = line.Substring(5, 11).Trim(),
                        Date = DateTime.ParseExact(line.Substring(16, 10), "yyyy-MM-dd", null),
                        Amount = decimal.Parse(line.Substring(26, 10).Trim())
                    };

                    result.Add(registro);
                }
            }

            return result;
        }
        */
    }

}
