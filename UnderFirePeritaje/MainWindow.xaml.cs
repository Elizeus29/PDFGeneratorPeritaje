using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using UnderFirePeritaje.Utils;
using UnderFirePeritaje.Models.Entity;

namespace UnderFirePeritaje
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Instancia de Client
            Client client = null;
            client = new Client();
            client.Id = 1;
            client.Name = "Alema";
            client.Address = "las lilas #1340";
            client.Commune = "La Florida";
            client.CreatedAt = DateTime.Now;
            client.UpdatedAt = DateTime.Now;

            // Instancia de User
            User user = null;
            user = new User();
            user.Id = 1;
            user.Name = "Jose Luis Alberto";
            user.LastName = "Apellido Dummy";
            user.Username = "usuario";
            user.Phone = "123456789";
            user.Email = "correo@dummy.com";
            user.Token = "token123";
            user.EmailVerifiedAt = DateTime.Now;
            user.Password = "password";
            user.Role = 1;
            user.FirstConnection = true;
            user.RememberToken = "rememberToken";
            user.DeletedAt = null;
            user.CreatedAt = DateTime.Now;
            user.UpdatedAt = DateTime.Now;
            user.UniqueGUID = "guid-usuario";

            // Instancia de Batch y asociación con Client y User
            Batch batch = null;
            batch = new Batch();
            batch.Id = 1;
            batch.ClientId = client.Id;
            batch.UserId = user.Id;
            batch.CreatedAt = DateTime.Now;
            batch.UpdatedAt = DateTime.Now;
            batch.TotalMeters = 10;
            batch.TotalMetersApproved = 8;
            batch.TotalMetersRejected = 1;
            batch.TotalMetersReviewed = 9;
            batch.UniqueIdentifier = 12345;
            batch.RequestDate = DateTime.Now;   //viene de un campo 
            batch.Client = client;

            // Instancia de Meter y asociación con Batch
            Meter meter = null;
            meter = new Meter();
            meter.Id = 1;
            meter.Brand = "COMPLANT /CLP";
            meter.Model = "CPL ASS 01";
            meter.Type = MeterType.Electric;
            meter.Series = "1229163";
            meter.NominalTension = "220V";
            meter.CurrentNominal = "10A";
            meter.CurrentMax = "50A";
            meter.MeasureConstant = "3200 imp/kwh";
            meter.ExactClass = "2";
            meter.Frequency = "50Hz";
            meter.Digits = "5:1";
            meter.Status = "Usado";
            meter.Register = "18597";
            meter.ManufacturedYear = 2004;
            meter.ManufacturedCountry = "China";
            meter.ClientNumber = "1094235";
            meter.ClienteAddress = "San Daniel 4820";
            meter.ClientCommune = "Peñalolen";
            meter.Owner = "Cliente";
            meter.Provider = "Engie";
            meter.BatchId = batch.Id;
            meter.CreatedAt = DateTime.Now;
            meter.UpdatedAt = DateTime.Now;
            meter.FrontImage = "front.jpg";
            meter.SideImage = "side.jpg";
            meter.Batch = batch;

            // Instancia de WorkTable
            WorkTable workTable = null;
            workTable = new WorkTable();
            workTable.Id = 1;
            workTable.Name = "PME-002";
            workTable.Description = "Descripción dummy";
            workTable.ModelBrand = "CL1000";
            workTable.ExactClass = "CL0.05";
            workTable.Series = "20201788-1";
            workTable.CertNumber = "Cert N°67";
            workTable.CertIssuer = "Tecnored";
            workTable.MeterType = MeterType.Electric;
            workTable.DeletedAt = null;
            workTable.CreatedAt = DateTime.Now;
            workTable.UpdatedAt = DateTime.Now;
            workTable.UniqueGUID = Guid.NewGuid().ToString();

            // Instancias de VisualMeter y asociación con MeterType
            VisualMeterFailure visualMeterFailure = null;
            visualMeterFailure = new VisualMeterFailure();
            visualMeterFailure.Id = 1;
            visualMeterFailure.Name = "Falla Visual Dummy";
            visualMeterFailure.MeterType = MeterType.Electric;
            visualMeterFailure.CreatedAt = DateTime.Now;
            visualMeterFailure.UpdatedAt = DateTime.Now;

            VisualFunction visualFunction = null;
            visualFunction = new VisualFunction();
            visualFunction.Id = 1;
            visualFunction.Name = "Función Visual Dummy";
            visualFunction.MeterType = MeterType.Electric;
            visualFunction.CreatedAt = DateTime.Now;
            visualFunction.UpdatedAt = DateTime.Now;

            VisualRegistrator visualRegistrator = null;
            visualRegistrator = new VisualRegistrator();
            visualRegistrator.Id = 1;
            visualRegistrator.Name = "Registrador Visual Dummy";
            visualRegistrator.MeterType = MeterType.Electric;
            visualRegistrator.CreatedAt = DateTime.Now;
            visualRegistrator.UpdatedAt = DateTime.Now;

            VisualCover visualCover = null;
            visualCover = new VisualCover();
            visualCover.Id = 1;
            visualCover.Name = "Cubierta Visual Dummy";
            visualCover.MeterType = MeterType.Electric;
            visualCover.CreatedAt = DateTime.Now;
            visualCover.UpdatedAt = DateTime.Now;

            VisualSeal visualSeal = null;
            visualSeal = new VisualSeal();
            visualSeal.Id = 1;
            visualSeal.Name = "Tapa Registradora Suelta";
            visualSeal.MeterType = MeterType.Electric;
            visualSeal.CreatedAt = DateTime.Now;
            visualSeal.UpdatedAt = DateTime.Now;

            // Instancia de Execution y asociación con las demás entidades
            Execution execution = null;
            execution = new Execution();
            execution.Id = 1;
            execution.MeterId = meter.Id;
            execution.Test100_1 = -99.99f;
            execution.Test10_1 = -99.99f;
            execution.Test100_05 = null;
            execution.Test10_05 = null;
            execution.TestStart = TestStatus.Approved;
            execution.TestEmptyStart = TestStatus.NotExecuted;
            execution.Accomplished = false;
            execution.UserId = user.Id;
            execution.CreatedAt = DateTime.Now;
            execution.UpdatedAt = DateTime.Now;
            execution.FrontImage = "front.jpg";
            execution.SideImage = "side.jpg";
            execution.WorkTableId = workTable.Id;
            execution.Meter = meter;
            execution.User = user;
            execution.WorkTable = workTable;
            execution.VisualMeterFailure = visualMeterFailure;
            execution.VisualFunction = visualFunction;
            execution.VisualRegistrator = visualRegistrator;
            execution.VisualCover = visualCover;
            execution.VisualSeal = visualSeal;

            PdfGenerator pdfGenerator = new PdfGenerator(execution);
        }
    }
}