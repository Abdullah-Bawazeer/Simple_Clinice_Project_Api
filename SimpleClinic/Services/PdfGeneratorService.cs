using iText.IO.Font;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.StyledXmlParser.Jsoup.Nodes;
using SimpleClinic.Model;
using SimpleClinic.Services.IServices;
using System.Security.Cryptography.Xml;
using System.Threading.Tasks;

namespace SimpleClinic.Services
{
    public class PdfGeneratorService : IPdfGeneratorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PdfGeneratorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<byte[]> GenerateMedicalRecordPdf(int medicalRecordId)
        {
            // 1. الحصول على البيانات من قاعدة البيانات
            var medicalRecord = await _unitOfWork.MedicalRecords.FindByIDAsync(medicalRecordId);
            if (medicalRecord == null)
            {
                return null; // التعامل مع الخطأ
            }

            // قم بتغيير هذا المسار إلى خط يدعم اللغة العربية موجود في مشروعك
            // مثلاً، خط Arial.ttf
            string fontPath = "Path/To/Your/Fonts/Arial.ttf";

            using (var stream = new MemoryStream())
            {
                using (var writer = new PdfWriter(stream))
                {
                    using (var pdf = new PdfDocument(writer))
                    {
                        // **هنا التعريف الصحيح للكائن Document**
                        var document = new iText.Layout.Document(pdf);

                        // **تحميل الخط العربي**
                        // هذا السطر ضروري جداً لكي لا تظهر الحروف العربية متقطعة
                        PdfFont arabicFont = PdfFontFactory.CreateFont(fontPath, PdfEncodings.IDENTITY_H);

                        // 3. إضافة المحتوى (الآن سيتم قبول هذه الأوامر)
                        document.Add(new Paragraph("السجل الطبي")
                            .SetFont(arabicFont)
                            .SetTextAlignment(TextAlignment.CENTER)
                            .SetFontSize(20));

                        document.Add(new Paragraph($" Patient Name: Abdullah Bawazeer ")
                            .SetFont(arabicFont));
                        document.Add(new Paragraph($" Doctor Name: Salem Bawazeer")
                            .SetFont(arabicFont));
                        document.Add(new Paragraph($"Date: {DateTime.UtcNow}")
                            .SetFont(arabicFont));

                        //document.Add(new Paragraph("Digontic: Pain")
                        //    .SetFont(arabicFont)
                        //    .SetBold());
                        //document.Add(new Paragraph(medicalRecord.Diagnosis)
                        //    .SetFont(arabicFont));

                        //document.Add(new Paragraph("الوصفة الطبية:")
                        //    .SetFont(arabicFont)
                        //    .SetBold());
                        //foreach (var prescription in medicalRecord.Prescriptions)
                        //{
                        //    document.Add(new ListItem($"{prescription.DrugName} - {prescription.Dosage}")
                        //        .SetFont(arabicFont));
                        //}

                        // 4. توليد وإضافة الباركود
                        // هذا الجزء يعتمد على مكتبة أخرى، ستحتاج إلى تطبيقها هنا
                        // ... (كود توليد الباركود)

                        // 5. إغلاق المستند
                        document.Close();
                    }
                }
                return stream.ToArray();
            }
        }
    }
}

