using System;
using System.IO;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Windows;
using System.Windows.Media;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Org.BouncyCastle.Pqc.Crypto.Lms;
using UnderFireDesktop.Utils;
using UnderFirePeritaje.Models.Entity;

namespace UnderFirePeritaje.Utils
{
    public class PdfGenerator
    {
        string outputFile;

        Execution? execution = null;

        static float marginTop = 92f;
        static float marginLeft = 40f;
        static float marginRight = 80f;
        static float marginBottom = 43f;
        static float HeaderHeight = 135;
        Document doc = new Document(PageSize.LETTER, marginLeft, marginRight, marginTop, marginBottom);
              
        private bool useDocNumberForFileName = false;
        private DateTime printDate = DateTime.Now;


        public PdfGenerator(Execution exec)
        {
            this.execution = exec;
            CreateDocument();
        }
        
        private void CreateDocument()
        {
            doc.AddTitle($"Informe Medidor N° IDP 1-2021");
            var fileName = "INFORME 11223344";
            outputFile = FileSystem.GetPrintPath($"Informe Medidor N\u00b0 {fileName}.pdf");

            // Borra el archivo si existe
            if (File.Exists(outputFile))
            {
                File.Delete(outputFile);
            }

            string directoryPath = Path.GetDirectoryName(outputFile);

            // Crea el directorio si no existe
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            using (FileStream stream = new FileStream(outputFile, FileMode.Create))
            {
                PdfWriter writer = PdfWriter.GetInstance(doc, stream);
                doc.Open();

                // Imágenes (superiores e inferiores)               
                CreateTableImage1(doc); //logo1
                CreateTableImage2(doc); //logo2

                CreateTableImage3(doc); //timbre
                CreateTableImage4(doc); //firma operador
                CreateTableImage5(doc); //firma jefe

                //Tablas para titulos
                CreateTableTitle(writer);
                CreateTableSubTitle(writer);

                // Tablas en orden de creación común a ambos tipos de documento
                CreateTableHeader(writer);
                CreateTableSubHeader(writer);

                // Tablas específicas de Monofásico
                CreateTable1Monophasic(writer); //antecedentes del medidor
                CreateTable2Monophasic(writer); //equipo de ensayo
                
                CreateTable3Monophasic(writer); //antecedentes del cliente
                CreateTable4Monophasic(writer); //datos del informe
                CreateTable5Monophasic(writer); //método de ensayo

                CreateTable6Monophasic(writer);
                CreateTable7FrontImage(writer); //foto frontal medidor

                CreateTable8Monophasic(writer);
                CreateTable9LateralImage(writer); //foto lateral medidor

                CreateTable10(writer);
                CreateTable11(writer);
                CreateTable12(writer);
                CreateTable13(writer);
                CreateTable14(writer);

                //al final cargamos las 2 imagenes del medidor
                createTableImage6(doc);
                createTableImage7(doc);

                doc.Close();
            }

            Console.WriteLine($"Documento  PDF creado exitosamente.");
        }

        private void CreateTableTitle(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(1);
            table.TotalWidth = doc.PageSize.Width - 300;

            table.AddCell(CreateCell("INFORME DE ENSAYO", 2, 8, 14, paddingright: 20, style: 1));

            table.WriteSelectedRows(0, -1, marginLeft + 15, doc.PageSize.Height - 60, writer.DirectContent);
        }

        private void CreateTableSubTitle(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(1);
            table.TotalWidth = doc.PageSize.Width - 300;

            table.AddCell(CreateCell("Peritaje para Medidor Monofásico", 2, 8, 14, paddingright: 20, style: 1));

            table.WriteSelectedRows(0, -1, marginLeft + 35, doc.PageSize.Height - 75, writer.DirectContent);
        }

        private void createTableImage6(Document doc)
        {
            //imagen frontal a insertar
            iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(ObtenerRutaInstalacion() + @"\Assets\img\firma.png");
            img.BorderWidth = 0;
            img.ScalePercent(60);
            img.SetAbsolutePosition(430, 285); //mover X - mover Y

            doc.Add(img);
        }

        private void createTableImage7(Document doc)
        {
            //imagen lateral a insertar
            iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(ObtenerRutaInstalacion() + @"\Assets\img\firma.png");
            img.BorderWidth = 0;
            img.ScalePercent(60);
            img.SetAbsolutePosition(430, 175); //mover X - mover Y

            doc.Add(img);
        }

        public string ObtenerRutaInstalacion()
        {
            string rutaEjecutable = Assembly.GetEntryAssembly().Location;
            string directorioInstalacion = Path.GetDirectoryName(rutaEjecutable);

            return directorioInstalacion;
        }
        public void CreateTableImage1(Document doc)
        {
            iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(ObtenerRutaInstalacion() + @"\Assets\img\logo_underfire.png");
            img.BorderWidth = 0;
            img.ScalePercent(17);
            img.SetAbsolutePosition(-9, doc.PageSize.Height - 110);

            doc.Add(img);
        }
        public void CreateTableImage2(Document doc)
        {
            iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(ObtenerRutaInstalacion() + @"\Assets\img\logo_inn.png");
            img.BorderWidth = 0;
            img.ScalePercent(6);
            img.SetAbsolutePosition(doc.PageSize.Width - 162, doc.PageSize.Height - 70);

            doc.Add(img);
        }
        public void CreateTableImage3(Document doc)
        {
            iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(ObtenerRutaInstalacion() + @"\Assets\img\logo_timbre.png");
            img.BorderWidth = 0;
            img.ScalePercent(8.3f);
            img.SetAbsolutePosition(90, 55);

            doc.Add(img);
        }
        public void CreateTableImage4(Document doc)
        {
            iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(ObtenerRutaInstalacion() + @"\Assets\img\firma_joseluis.png");
            img.BorderWidth = 0;
            img.ScalePercent(27);
            img.SetAbsolutePosition(260, 42);

            doc.Add(img);
        }
        public void CreateTableImage5(Document doc)
        {
            iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(ObtenerRutaInstalacion() + @"\Assets\img\firma.png");
            img.BorderWidth = 0;
            img.ScalePercent(60);
            img.SetAbsolutePosition(430, 53);

            doc.Add(img);
        }

        public void CreateTableHeader(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(2);
            table.TotalWidth = doc.PageSize.Width - 300;


            table.AddCell(CreateCell("INFORME DE PERITAJE N°", 2, 8, 14, paddingright: 20, style: 1));

            // Validación de nulos para Meter y su Id
            var meterId = (this.execution?.Meter != null) ? this.execution.Meter.Id.ToString() : "";
            var year = printDate.Date.Year.ToString();

            table.AddCell(CreateCell($"IDP - {meterId} - {year}", horizontalAlignment: 1, fontSize: 8.5f, style: 1,
                                      bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f, bLeft: 0.5f));

            table.WriteSelectedRows(0, -1, marginLeft + 117, doc.PageSize.Height - (marginTop + 5), writer.DirectContent);
        }

        public void CreateTableSubHeader(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(1);
            table.TotalWidth = doc.PageSize.Width - marginRight;

            table.AddCell(CreateCell(
                "UNDERFIRE S.A Autorizado por la Superintendencia de Electricidad y Combustible como OLCA, según Resolución\r\nExenta N°2418 de fecha 03 de Enero de 2014", 1, 7.5f,
                bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f, bLeft: 0.5f));
            table.WriteSelectedRows(0, -1, marginLeft, doc.PageSize.Height - (marginTop + 25), writer.DirectContent);
        }
        public void CreateTable1Monophasic(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(2);
            table.TotalWidth = 260;

            // Celda 1
            PdfPCell cell = new PdfPCell(CreateCell("ANTECEDENTES DEL MEDIDOR DE ENERGÍA ELÉCTRICA", bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f, bLeft: 0.5f));
            cell.Colspan = 2;
            table.AddCell(cell);

            // Validaciones y valores dummy
            var meter = this.execution?.Meter;
            string brand = meter?.Brand ?? "";
            string model = meter?.Model ?? "";
            string type = meter != null ? meter.Type.GetDisplayName() : "";
            string series = meter?.Series ?? "";
            string nominalTension = meter?.NominalTension ?? "";
            string currentNominal = meter?.CurrentNominal ?? "";
            string currentMax = meter?.CurrentMax ?? "";
            string measureConstant = meter?.MeasureConstant ?? "";
            string exactClass = meter?.ExactClass ?? "";
            string frequency = meter?.Frequency ?? "";
            string digits = meter?.Digits ?? "";
            string status = meter?.Status ?? "";
            string register = meter?.Register ?? "";
            string manufacturedYear = (meter != null && meter.ManufacturedYear != 0) ? meter.ManufacturedYear.ToString() : "";
            string manufacturedCountry = meter?.ManufacturedCountry ?? "";

            // Celdas con valores validados
            table.AddCell(CreateCell("Marca", bLeft: 0.5f));
            table.AddCell(CreateCell($": {brand}", bRight: 0.5f));

            table.AddCell(CreateCell("Modelo", bLeft: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {model}", bRight: 0.5f, paddingtop: 5f));

            table.AddCell(CreateCell("Tipo", bLeft: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {type}", bRight: 0.5f, paddingtop: 5f));

            table.AddCell(CreateCell("N° de serie", bLeft: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {series}", bRight: 0.5f, paddingtop: 5f));            

            table.AddCell(CreateCell("Tensión Nominal", bLeft: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {nominalTension}", bRight: 0.5f, paddingtop: 5f));

            table.AddCell(CreateCell("Corriente Nominal", bLeft: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {currentNominal}", bRight: 0.5f, paddingtop: 5f));

            table.AddCell(CreateCell("Corriente Máxima", bLeft: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {currentMax}", bRight: 0.5f, paddingtop: 5f));

            table.AddCell(CreateCell("Constante de Medida", bLeft: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {measureConstant}", bRight: 0.5f, paddingtop: 5f));

            table.AddCell(CreateCell("Clase de Exactitud", bLeft: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {exactClass}", bRight: 0.5f, paddingtop: 5f)); 

            table.AddCell(CreateCell("Frecuencia", bLeft: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {frequency}", bRight: 0.5f, paddingtop: 5f));

            table.AddCell(CreateCell("Dígitos (Ent: Deci)", bLeft: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {digits}", bRight: 0.5f, paddingtop: 5f));

            table.AddCell(CreateCell("Estado del Medidor", bLeft: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {status}", bRight: 0.5f, paddingtop: 5f));

            table.AddCell(CreateCell("Registro (kWh)", bLeft: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {register}", bRight: 0.5f, paddingtop: 5f));            
            
            table.AddCell(CreateCell("Año de fabricación", bLeft: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {manufacturedYear}", bRight: 0.5f, paddingtop: 5f));

            table.AddCell(CreateCell("País de Fabricación", bLeft: 0.5f, bBottom: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {manufacturedCountry}", bRight: 0.5f, bBottom: 0.5f, paddingtop: 7f));


            table.WriteSelectedRows(0, -1, marginLeft, doc.PageSize.Height - (marginTop + 50), writer.DirectContent);
        }

        public void CreateTable2Monophasic(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(2);
            table.TotalWidth = 260;

            PdfPCell cell = new PdfPCell(CreateCell("EQUIPO DE ENSAYO", 0, bTop: 0.5f, bRight: 0.5f, bLeft: 0.5f, bBottom: 0.5f));
            cell.Colspan = 2;
            table.AddCell(cell);        

            var workTable = this.execution?.WorkTable;
            string name = workTable?.Name ?? "";
            string modelBrand = workTable?.ModelBrand ?? "";
            string series = workTable?.Series ?? "";
            string exactClass = workTable?.ExactClass ?? "";
            string certNumber = workTable?.CertNumber ?? "";
            string certIssuer = workTable?.CertIssuer ?? "";

            table.AddCell(CreateCell("Código Interno / Modelo", bLeft: 0.5f));
            table.AddCell(CreateCell($": {name} / {modelBrand}", bRight: 0.5f));

            table.AddCell(CreateCell("N° Serie / Clase Exactitud (%)", bLeft: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {series} / {exactClass}", bRight: 0.5f, paddingtop: 5f));

            table.AddCell(CreateCell("N° de Certificado / Emisor", bLeft: 0.5f, bBottom: 0.5f, paddingtop: 5f));
            table.AddCell(CreateCell($": {certNumber} / {certIssuer}", bRight: 0.5f, bBottom: 0.5f, paddingtop: 5f));



            table.WriteSelectedRows(0, -1, marginLeft, doc.PageSize.Height - (marginTop + 285), writer.DirectContent);
        }

        public void CreateTable3Monophasic(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(2);
            table.TotalWidth = 260;

            PdfPCell cell = new PdfPCell(CreateCell("ANTECEDENTES DEL CLIENTE", bLeft: 0.5f, bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f));
            cell.Colspan = 2;
            table.AddCell(cell);

            var meter = this.execution?.Meter;
            var batch = meter?.Batch;
            var client = batch?.Client;

            string clientNumber = meter?.ClientNumber ?? "";
            string clienteAddress = meter?.ClienteAddress ?? "";
            if (clienteAddress.Length > 34)
                clienteAddress = clienteAddress.Substring(0, 34);
            string clientCommune = meter?.ClientCommune ?? "";
            string owner = meter?.Owner ?? "";
            string clientName = client?.Name ?? "";
            string provider = meter?.Provider ?? "";

            table.AddCell(CreateCell("Número de Cliente", bLeft: 0.5f));
            table.AddCell(CreateCell($": {clientNumber}", bRight: 0.5f));

            table.AddCell(CreateCell("Dirección del Cliente", bLeft: 0.5f, paddingtop: 6f));
            table.AddCell(CreateCell($": {clienteAddress}", bRight: 0.5f, paddingtop: 6f));

            table.AddCell(CreateCell("Comuna", bLeft: 0.5f, paddingtop: 6f));
            table.AddCell(CreateCell($": {clientCommune}", bRight: 0.5f, paddingtop: 6f));

            table.AddCell(CreateCell("Propiedad del Medidor", bLeft: 0.5f, paddingtop: 6f));
            table.AddCell(CreateCell($": {owner}", bRight: 0.5f, paddingtop: 6f));

            table.AddCell(CreateCell("Solicitado por", bLeft: 0.5f, paddingtop: 6f));
            table.AddCell(CreateCell($": {clientName}", bRight: 0.5f, paddingtop: 6f));

            table.AddCell(CreateCell("Colaborador", bLeft: 0.5f, bBottom: 0.5f, paddingtop: 6f));
            table.AddCell(CreateCell($": {provider}", bRight: 0.5f, bBottom: 0.5f, paddingtop: 6f));

            table.WriteSelectedRows(0, -1, (doc.PageSize.Width / 2) + 7, doc.PageSize.Height - (marginTop + 50), writer.DirectContent);
        }

        public void CreateTable4Monophasic(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(2);
            table.TotalWidth = 260;

            PdfPCell cell = new PdfPCell(CreateCell("DATOS DEL INFORME", bLeft: 0.5f, bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f));
            cell.Colspan = 2;
            table.AddCell(cell);

            var meter = this.execution?.Meter;
            var batch = meter?.Batch;

            string meterId = meter?.Id.ToString() ?? "";
            string uniqueIdentifier = batch?.UniqueIdentifier.ToString() ?? "";
            string requestDate = batch?.RequestDate?.ToShortDateString() ?? "";
            string emissionDate = printDate.ToShortDateString();

            table.AddCell(CreateCell("N° de Informe", bLeft: 0.5f));
            table.AddCell(CreateCell($": {meterId}", bRight: 0.5f));

            table.AddCell(CreateCell("N° de Solicitud", bLeft: 0.5f, paddingtop: 6f));
            table.AddCell(CreateCell($": {uniqueIdentifier}", bRight: 0.5f, paddingtop: 6f));

            table.AddCell(CreateCell("Fecha de Solicitud", bLeft: 0.5f, paddingtop: 6f));
            table.AddCell(CreateCell($": {requestDate}", bRight: 0.5f, paddingtop: 6f));

            table.AddCell(CreateCell("Fecha de Emisión", bLeft: 0.5f, bBottom: 0.5f, paddingtop: 6f));
            table.AddCell(CreateCell($": {emissionDate}", bRight: 0.5f, bBottom: 0.5f, paddingtop: 6f));

            table.WriteSelectedRows(0, -1, (doc.PageSize.Width / 2) + 7, doc.PageSize.Height - (marginTop + 165), writer.DirectContent);
        }

        public void CreateTable5Monophasic(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(2);
            table.TotalWidth = 260;

            PdfPCell cell = new PdfPCell(CreateCell("MÉTODO Y CONDICIÓN DE ENSAYO", bLeft: 0.5f, bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f));
            cell.Colspan = 2;
            table.AddCell(cell);

            var meter = this.execution?.Meter;
            var user = this.execution?.User;

            string normActiva = meter != null ? meter.Type.GetNormByMeterType() : "";
            string laboratorista = user?.Name ?? "";

            table.AddCell(CreateCell("Método de Ensayo", bLeft: 0.5f));
            table.AddCell(CreateCell($": RE N°1480 SEC", bRight: 0.5f));

            table.AddCell(CreateCell("Norma Utilizada E. Activa", bLeft: 0.5f, paddingtop: 6f));
            table.AddCell(CreateCell($": {normActiva}", bRight: 0.5f, paddingtop: 6f));

            table.AddCell(CreateCell("Norma Utilizada E. Reactiva", bLeft: 0.5f, paddingtop: 6f));
            table.AddCell(CreateCell($": N/A", bRight: 0.5f, paddingtop: 6f));

            table.AddCell(CreateCell("Laboratorista", bLeft: 0.5f, paddingtop: 6f));
            table.AddCell(CreateCell($": {laboratorista}", bRight: 0.5f, paddingtop: 6f));

            table.AddCell(CreateCell("Temperatura y Humedad", bLeft: 0.5f, bBottom: 0.5f, paddingtop: 6f));
            table.AddCell(CreateCell($": 23° \u00B1 2°C  30-70% HR", bRight: 0.5f, bBottom: 0.5f, paddingtop: 6f));

            table.WriteSelectedRows(0, -1, (doc.PageSize.Width / 2) + 7, doc.PageSize.Height - (HeaderHeight + 209), writer.DirectContent);
        }


        public void CreateTable6Monophasic(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(4);
            table.TotalWidth = 360;

            PdfPCell cell = new PdfPCell(CreateCell("RESULTADOS DE LOS ENSAYO / ENERGÍA ACTIVA DIRECTA", bLeft: 0.5f, bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f, style: 1, horizontalAlignment: 1));
            cell.Colspan = 4;
            table.AddCell(cell);

            var meter = this.execution?.Meter;
            string norm = meter != null ? meter.Type.GetNormByMeterType() : "";

            string test100_1 = this.execution?.Test100_1 != null ? this.execution.Test100_1.ToString() : "";
            string test10_1 = this.execution?.Test10_1 != null ? this.execution.Test10_1.ToString() : "";
            string test100_05 = this.execution?.Test100_05 != null ? this.execution.Test100_05.ToString() : "";
            string test10_05 = this.execution?.Test10_05 != null ? this.execution.Test10_05.ToString() : "";
            string testStart = this.execution != null ? this.execution.TestStart.GetDisplayName().ToString() : "";
            string testEmptyStart = this.execution != null ? this.execution.TestEmptyStart.GetDisplayName().ToString() : "";

            table.AddCell(CreateCell($"Ensayo Punto 8.1 \r\n {norm}", bLeft: 0.5f, bBottom: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell("Resultado", bLeft: 0.5f, bBottom: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell($"Ensayo Punto 8.3 \r\n {norm}", bLeft: 0.5f, bBottom: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell("Resultado", bLeft: 0.5f, bBottom: 0.5f, bRight: 0.5f, horizontalAlignment: 1));

            table.AddCell(CreateCell("Límites del Error  \r\n (% * lb)", bLeft: 0.5f, bBottom: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell("Error (\u00B1 1%)", bLeft: 0.5f, bBottom: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell("Arranque y Marcha \r\n en Vacío", bLeft: 0.5f, bBottom: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell("Cumple \r\n (Si/No)", bLeft: 0.5f, bBottom: 0.5f, bRight: 0.5f, horizontalAlignment: 1));

            table.AddCell(CreateCell("100%ln FP1", bLeft: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell(test100_1, bLeft: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell("", bLeft: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell("", bLeft: 0.5f, bRight: 0.5f, horizontalAlignment: 1));

            table.AddCell(CreateCell("10%ln FP1", bLeft: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell(test10_1, bLeft: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell("Arranque", bLeft: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell(testStart, bLeft: 0.5f, bRight: 0.5f, horizontalAlignment: 1));

            table.AddCell(CreateCell("100%ln FP0.5", bLeft: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell(test100_05, bLeft: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell("Marcha en Vacío", bLeft: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell(testEmptyStart, bLeft: 0.5f, bRight: 0.5f, horizontalAlignment: 1));

            table.AddCell(CreateCell("10%ln FP0.5", bLeft: 0.5f, bBottom: 0.5f, paddingbottom: 5, horizontalAlignment: 1));
            table.AddCell(CreateCell(test10_05, bLeft: 0.5f, bBottom: 0.5f, paddingbottom: 5, horizontalAlignment: 1));
            table.AddCell(CreateCell("", bLeft: 0.5f, bBottom: 0.5f, paddingbottom: 5, horizontalAlignment: 1));
            table.AddCell(CreateCell("", bLeft: 0.5f, bRight: 0.5f, paddingbottom: 5, bBottom: 0.5f, horizontalAlignment: 1));

            table.WriteSelectedRows(0, -1, marginLeft, doc.PageSize.Height - (marginTop + 342), writer.DirectContent);
        }

        public void CreateTable7FrontImage(PdfWriter writer)
        {


            PdfPTable table = new PdfPTable(1);
            table.TotalWidth = 167;

            PdfPCell cell = new PdfPCell(CreateCell("Imagen Frontal del Medidor", bLeft: 0.5f, bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f, horizontalAlignment: 1));
            cell.Colspan = 4;
            table.AddCell(cell);

            //recuadro de la tabla
            table.AddCell(CreateCell("\r\n", bLeft: 0.5f, bRight:0.5f, paddingbottom:5, paddingtop:5, bBottom: 0.5f, fixedHeight: 87f));            

            table.WriteSelectedRows(0, -1, (doc.PageSize.Width / 2) + 100, doc.PageSize.Height - (marginTop + 342), writer.DirectContent);

        }
        public void CreateTable8Monophasic(PdfWriter writer)
        {


            PdfPTable table = new PdfPTable(5);
            table.TotalWidth = 360;

            PdfPCell cell = new PdfPCell(CreateCell("RESULTADOS DE LA INSPECCIÓN VISUAL", bLeft: 0.5f, bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f, style: 1, horizontalAlignment: 1));
            cell.Colspan = 5;
            table.AddCell(cell);

            // Validar nulos y asignar valores dummy
            string visualFunction = this.execution?.VisualFunction?.Name ?? "";
            string visualMeterFailure = this.execution?.VisualMeterFailure?.Name ?? "";
            string visualRegistrator = this.execution?.VisualRegistrator?.Name ?? "";
            string visualCover = this.execution?.VisualCover?.Name ?? "";
            string visualSeal = this.execution?.VisualSeal?.Name ?? "";

            table.AddCell(CreateCell("Funcionamiento", bLeft: 0.5f, bBottom: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell("Falla del Medidor", bLeft: 0.5f, bBottom: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell("Registrador", bLeft: 0.5f, bBottom: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell("Cubierta", bLeft: 0.5f, bBottom: 0.5f, horizontalAlignment: 1));
            table.AddCell(CreateCell("Sello Cubierta", bLeft: 0.5f, bBottom: 0.5f, bRight: 0.5f, horizontalAlignment: 1));

            table.AddCell(CreateCell(visualFunction, bLeft: 0.5f, bBottom: 0.5f, paddingtop: 25f, horizontalAlignment: 1, fixedHeight: 75f));
            table.AddCell(CreateCell(visualMeterFailure, bLeft: 0.5f, bBottom: 0.5f, paddingtop: 25f, horizontalAlignment: 1, fixedHeight: 75f));
            table.AddCell(CreateCell(visualRegistrator, bLeft: 0.5f, bBottom: 0.5f, paddingtop: 25f, horizontalAlignment: 1, fixedHeight: 75f));
            table.AddCell(CreateCell(visualCover, bLeft: 0.5f, bBottom: 0.5f, paddingtop: 25f, horizontalAlignment: 1, fixedHeight: 75f));
            table.AddCell(CreateCell(visualSeal, bLeft: 0.5f, bBottom: 0.5f, paddingtop: 25f, bRight: 0.5f, horizontalAlignment: 1, fixedHeight: 75f));

            table.WriteSelectedRows(0, -1, marginLeft, doc.PageSize.Height - (marginTop + 445), writer.DirectContent);


        }

        public void CreateTable9LateralImage(PdfWriter writer)
        {


            PdfPTable table = new PdfPTable(1);
            table.TotalWidth = 167;

            PdfPCell cell = new PdfPCell(CreateCell("Imagen Lateral del Medidor", bLeft: 0.5f, bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f, horizontalAlignment: 1));
            cell.Colspan = 4;
            table.AddCell(cell);

            //reacuadro de la tabla
            table.AddCell(CreateCell("\r\n", bLeft: 0.5f, bRight: 0.5f, paddingbottom: 5, paddingtop: 5, bBottom: 0.5f, fixedHeight: 86f));

            table.WriteSelectedRows(0, -1, (doc.PageSize.Width / 2) + 100, doc.PageSize.Height - (marginTop + 445), writer.DirectContent);

        }
        public void CreateTable10(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(1);

            table.TotalWidth = doc.PageSize.Width - marginRight;

            table.AddCell(CreateCell("N/R = Ensayo No Realizado o No se puede realizar el ensayo. SI = Medidor Cumple. N/A = Ensayo No Aplica. NO = Medidor No Cumple."));
            

            table.WriteSelectedRows(0, -1, marginLeft, doc.PageSize.Height - (marginTop + 545), writer.DirectContent);
        }

        public void CreateTable11(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(1);
            table.TotalWidth = doc.PageSize.Width - marginRight;

            Font normal = new Font(Font.FontFamily.HELVETICA, 7.5f, Font.NORMAL);
            Font bold = new Font(Font.FontFamily.HELVETICA, 7.5f, Font.BOLD);

            string meterResult = $"{(this.execution.Accomplished ? "CUMPLE":"NO CUMPLE")}";

            Phrase frase = new Phrase();
            frase.Add(new Chunk("De acuerdo a los resultados obtenidos, el medidor individualizado: ", normal));
            frase.Add(new Chunk(meterResult, bold));
            frase.Add(new Chunk(" los requisitos del protocolo de verificación de medidores de energía eléctrica establecido por la Superintendencia de Electricidad y Combustible (SEC).\r\n", normal));
            frase.Add(new Chunk("Este informe de ensayo solo puede ser difundido completamente, sin modificaciones. La incertidumbre expandida tiene un valor de 0.1 %, con el nivel de confianza del 95%, con un factor de cobertura K=2. El informe de ensayo sin firma y timbre carece de validez.", normal));

            PdfPCell cell = new PdfPCell(frase);
            cell.BorderWidthLeft = 0.5f;
            cell.BorderWidthTop = 0.5f;
            cell.BorderWidthRight = 0.5f;
            cell.BorderWidthBottom = 0.5f;

            table.AddCell(cell);

            table.WriteSelectedRows(0, -1, marginLeft, doc.PageSize.Height - (marginTop + 565), writer.DirectContent);
        }

        public void CreateTable12(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(3);

            table.TotalWidth = doc.PageSize.Width - marginRight;

            table.AddCell(CreateCell("\r\n Timbre Laboratorio", 1, 7.5f, 0, 0));
            table.AddCell(CreateCell("José Luis Rosales \r\n Técnico Especialista", 1, 7.5f, 0, 0));
            table.AddCell(CreateCell("José Rocuant \r\n Responsable Técnico", 1, 7.5f, 0, 0));


            table.WriteSelectedRows(0, -1, marginLeft, doc.PageSize.Height - (marginTop + 625), writer.DirectContent);
        }
        public void CreateTable13(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(6);

            table.TotalWidth = doc.PageSize.Width - marginRight;

            table.AddCell(CreateCell("Código", 1, bLeft: 0.5f, bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f));
            table.AddCell(CreateCell("F-EIE-01-P", 1, bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f));
            table.AddCell(CreateCell("Versión", 1, bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f));
            table.AddCell(CreateCell("1.0", 1, bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f));
            table.AddCell(CreateCell("Fecha del formato", 1, bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f));
            table.AddCell(CreateCell("29.04.2021", 1, bTop: 0.5f, bRight: 0.5f, bBottom: 0.5f));


            table.WriteSelectedRows(0, -1, marginLeft, doc.PageSize.Height - (marginTop + 650), writer.DirectContent);
        }
        public void CreateTable14(PdfWriter writer)
        {
            PdfPTable table = new PdfPTable(1);

            table.TotalWidth = doc.PageSize.Width - marginRight;

            table.AddCell(CreateCell(
                "Parque de Negocios Enea - Río Refugio N°9638 - Pudahuel - Santiago - Teléfono: (56-2) 2 2495 4000  \n " +
                "www.underfire.com  -  Mail: laboratorio@underfire.cl", 1));


            table.WriteSelectedRows(0, -1, marginLeft, doc.PageSize.Height - (marginTop + 665), writer.DirectContent);
        }
     
        public PdfPCell CreateCell(string parrafo, int horizontalAlignment = 0, float fontSize = 7.5f,
            float fixedHeight = 0, int paddingleft = 2, int paddingright = 0, int style = 0,
            float bTop = 0, float bRight = 0, float bBottom = 0, float bLeft = 0, float paddingtop = 2,  float paddingbottom = 2)
        {
            //le paso el texto, se crea una frase y con ella una celda
            PdfPCell cell = new PdfPCell(new Phrase(parrafo, new Font(Font.FontFamily.HELVETICA, fontSize, style)));
            cell.HorizontalAlignment = horizontalAlignment;
            cell.FixedHeight = fixedHeight;
            cell.PaddingLeft = paddingleft;
            cell.PaddingRight = paddingright;
            cell.PaddingTop = paddingtop;
            cell.PaddingBottom = paddingbottom;

            cell.BorderWidthTop = bTop;
            cell.BorderWidthRight = bRight;
            cell.BorderWidthBottom = bBottom;
            cell.BorderWidthLeft = bLeft;

            return cell;
        }
    }
}
