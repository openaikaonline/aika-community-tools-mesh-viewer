using HelixToolkit.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Mesh_Viewer.Data;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.Win32;

namespace Mesh_Viewer
{
    /// <summary>
    /// Interação lógica para MainWindow.xam
    /// </summary>
    public partial class MainWindow : Window
    {
        ModelVisual3D device3D;
        MeshFileStruct meshFile;

        public MainWindow()
        {
            InitializeComponent();
        }

        private Model3D Display3d(MeshFileStruct mesh)
        {
            Model3D device = null;
            try
            {
                var builder = new HelixToolkit.Wpf.MeshBuilder();

                MeshGeometry3D _mesh = builder.ToMesh();

                Point3DCollection _vertices = new Point3DCollection();
                for (int i = 0; i < mesh.vertices.Length; i++)
                {
                    _vertices.Add(new Point3D(mesh.vertices[i].x, mesh.vertices[i].y, mesh.vertices[i].z));
                }

                _mesh.Positions = _vertices;


                Int32Collection _trianglesIndex = new Int32Collection();
                for (int i = 0; i < mesh.triangles.Length; i++)
                {
                    _trianglesIndex.Add(mesh.triangles[i]);
                }

                _mesh.TriangleIndices = _trianglesIndex;

                device = new GeometryModel3D(_mesh, Materials.White);
            }
            catch (Exception e)
            {
                MessageBox.Show("Exception Error : " + e.StackTrace);
            }
            return device;
        }

        private void LoadMeshFile(string fileName)
        {
            viewPort3d.Children.Clear();
            viewPort3d.Children.Add(new DefaultLights());

            meshFile = MeshFile.FromFile(fileName);

            device3D = new ModelVisual3D();
            device3D.Content = Display3d(meshFile);
            viewPort3d.Children.Add(device3D);

            viewPort3d.ZoomExtents();
        }


        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            viewPort3d.CameraController.CameraUpDirection = new Vector3D(0, 1, 0);
            viewPort3d.CameraRotationMode = CameraRotationMode.Trackball;

            viewPort3d.RotateGesture = new MouseGesture(MouseAction.LeftClick);

            gpModelInfo.Visibility = Visibility.Hidden;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();

            fileDialog.Filter = "AIKA Mesh (*.msh)|*.msh";

            fileDialog.CheckFileExists = true;
            fileDialog.CheckPathExists = true;

            if ((bool)fileDialog.ShowDialog())
            {
                LoadMeshFile(fileDialog.FileName);

                txtFileName.Text = fileDialog.SafeFileName;
                gpModelInfo.Visibility = Visibility.Visible;

                lblVerticesCount.Content = meshFile.vertices.Length;
                lblTrianglesCount.Content = meshFile.triangles.Length / 3;
                lblChunkSize.Content = meshFile.header.chunkSize;
                lblBonesCount.Content = meshFile.header.bonesCount;
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog fileDialog = new SaveFileDialog();

            fileDialog.Filter = "COLLADA Model (*.dae)|*.dae";

            fileDialog.CheckPathExists = true;

            if ((bool)fileDialog.ShowDialog())
            {
                ColladaFile modelFile = new ColladaFile(meshFile);
                modelFile.SaveToFile(fileDialog.FileName);

                MessageBox.Show("File "+ fileDialog .SafeFileName+ " exported with success", "Exportation Success", MessageBoxButton.OK, MessageBoxImage.Information, MessageBoxResult.OK);
            }
        }
    }
}
