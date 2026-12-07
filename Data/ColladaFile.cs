using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;
using System.Xml.Linq;


namespace Mesh_Viewer.Data
{
    public class ColladaFile
    {
        private Vector3[] _vertices;
        private int[] _triangles;
        private Vector2[] _uvs;
        private Vector3[] _normals;
        private MeshFileStruct _meshFile;

        private XDocument _document;
        private XElement root;

        public ColladaFile()
        {
            this._vertices = new Vector3[6];
            this._triangles = new int[5];
            this._uvs = new Vector2[5];
            this._normals = new Vector3[5];

            _document = new XDocument();
        }

        public ColladaFile(Vector3[] vertices, int[] triangles, Vector2[] uvs, Vector3[] normals)
        {
            this._vertices = vertices;
            this._triangles = triangles;
            this._uvs = uvs;
            this._normals = normals;

            _document = new XDocument();
        }

        public ColladaFile(MeshFileStruct meshFile)
        {
            this._vertices = meshFile.vertices;
            this._triangles = meshFile.triangles;
            this._uvs = meshFile.uvs;
            this._normals = meshFile.normals;

            this._meshFile = meshFile;

            _document = new XDocument();
        }

        private void GenerateHeader()
        {
            XNamespace _rootNs = "http://www.collada.org/2005/11/COLLADASchema";
            root = new XElement(_rootNs + "COLLADA",new XAttribute("version", "1.4.1"));

            XElement eAsset = new XElement("asset", new XElement("contributor", new XElement("authoring_tool", "xDarkNightx mesh converter 0.1")));

            string now = DateTime.Now.ToString("yyyy-MM-ddThh:mm:ss");

            eAsset.Add(new XElement("created", now));
            eAsset.Add(new XElement("modified", now));
            eAsset.Add(new XElement("unit", new XAttribute("name", "meter"), new XAttribute("meter", "1")));
            eAsset.Add(new XElement("up_axis", "Y_UP"));

            root.Add(eAsset);
        }

        private void GenerateScene()
        {
            if (root == null)
            {
                return;
            }

            XElement eVisualScences = new XElement("library_visual_scenes");
            XElement eScene = new XElement("visual_scene", new XAttribute("id", "Scene"));
            eVisualScences.Add(eScene);

            if (_meshFile.bones.Length <= 0)
            {
                XElement eMainNode = new XElement("node", new XAttribute("name", "MeshData"),
                    new XElement("instance_geometry", new XAttribute("name", "Mesh"), new XAttribute("url", "#ModelMesh"),
                        new XElement("bind_material",
                            new XElement("technique_common",
                                new XElement("instance_material", new XAttribute("symbol", "ModelMaterial"), new XAttribute("target", "#ModelMaterial"),
                                    new XElement("bind_vertex_input", new XAttribute("semantic", "UVMap"), new XAttribute("input_semantic", "TEXCOORD"), new XAttribute("input_set", "0"))
                                )
                            )
                        )
                    )
                );

                eScene.Add(eMainNode);
            } else
            {
                XElement eMainNode = new XElement("node", new XAttribute("id", "Armature"), new XAttribute("type", "NODE"));

                for (int i = 0; i < _meshFile.bones.Length; i++)
                {
                    XElement eBone = new XElement("node", new XAttribute("id", _meshFile.bones[i].ID), new XAttribute("sid", _meshFile.bones[i].ID), new XAttribute("type", "JOINT"),
                        new XElement("matrix", new XAttribute("sid", "transform"), GenerateSingleBoneTransformArray(i, false))
                    );


                    eMainNode.Add(eBone);
                }

                XElement eMeshNode = new XElement("node", new XAttribute("id", "MeshData"), new XAttribute("name", "MeshData"), new XAttribute("type", "NODE"));
                XElement eController = new XElement("instance_controller", new XAttribute("url", "#Armature_MeshData"));

                for (int i = 0; i < _meshFile.bones.Length; i++)
                {
                    eController.Add(new XElement("skeleton", "#"+ _meshFile.bones[i].ID));
                }

                eController.Add(new XElement("bind_material",
                            new XElement("technique_common",
                                new XElement("instance_material", new XAttribute("symbol", "ModelMaterial"), new XAttribute("target", "#ModelMaterial"),
                                    new XElement("bind_vertex_input", new XAttribute("semantic", "UVMap"), new XAttribute("input_semantic", "TEXCOORD"), new XAttribute("input_set", "0"))
                                )
                            )
                        ));

                eMeshNode.Add(eController);

                eScene.Add(eMainNode);
                eScene.Add(eMeshNode);
            }

            root.Add(eVisualScences);
        }

        private void GenerateMaterials()
        {
            if (root == null)
            {
                return;
            }

            XElement eMaterials = new XElement("library_materials");

            XElement eMainMaterial = new XElement("material", new XAttribute("id", "ModelMaterial"), new XAttribute("name", "material_0"),
                new XElement("instance_effect", new XAttribute("url", "#MaterialEffect"))
            );

            eMaterials.Add(eMainMaterial);

            root.Add(eMaterials);
        }

        private void GenerateGeometry()
        {
            if (root == null)
            {
                return;
            }

            XElement mesh = new XElement("mesh");
            XElement eGeometry = new XElement("library_geometries", new XElement("geometry", new XAttribute("id", "ModelMesh"), mesh));

            XElement eVerticesArray = new XElement("source", new XAttribute("id", "verticesArray"),
                new XElement("float_array", new XAttribute("id", "verticesFloatArray"), new XAttribute("count", this._vertices.Length * 3), this.GenerateVerticesArray()),
                new XElement("technique_common", new XElement("accessor", new XAttribute("count", this._vertices.Length), new XAttribute("source", "#verticesFloatArray"), new XAttribute("stride", "3"),
                        new XElement("param", new XAttribute("name", "X"), new XAttribute("type", "float")),
                        new XElement("param", new XAttribute("name", "Y"), new XAttribute("type", "float")),
                        new XElement("param", new XAttribute("name", "Z"), new XAttribute("type", "float"))   
                ))
            );
            mesh.Add(eVerticesArray);

            XElement eNormalsArray = new XElement("source", new XAttribute("id", "normalsArray"),
                new XElement("float_array", new XAttribute("id", "normalFloatsArray"), new XAttribute("count", this._vertices.Length * 3), this.GenerateNormalsArray()),
                new XElement("technique_common", new XElement("accessor", new XAttribute("count", this._vertices.Length), new XAttribute("source", "#normalFloatsArray"), new XAttribute("stride", "3"),
                    new XElement("param", new XAttribute("name", "X"), new XAttribute("type", "float")),
                    new XElement("param", new XAttribute("name", "Y"), new XAttribute("type", "float")),
                    new XElement("param", new XAttribute("name", "Z"), new XAttribute("type", "float"))
                ))
            );
            mesh.Add(eNormalsArray);

            XElement eUvsArray = new XElement("source", new XAttribute("id", "UVsArray"),
                new XElement("float_array", new XAttribute("id", "uvsFloatsArray"), new XAttribute("count", this._vertices.Length * 2), this.GenerateUVsArray()),
                new XElement("technique_common", new XElement("accessor", new XAttribute("count", this._vertices.Length), new XAttribute("source", "#uvsFloatsArray"), new XAttribute("stride", "2"),
                    new XElement("param", new XAttribute("name", "S"), new XAttribute("type", "float")),
                    new XElement("param", new XAttribute("name", "T"), new XAttribute("type", "float"))
                ))
            );
            mesh.Add(eUvsArray);

            XElement eVertices = new XElement("vertices", new XAttribute("id", "ModelVertices"),
                new XElement("input", new XAttribute("semantic", "POSITION"), new XAttribute("source", "#verticesArray")),
                new XElement("input", new XAttribute("semantic", "NORMAL"), new XAttribute("source", "#normalsArray")),
                new XElement("input", new XAttribute("semantic", "TEXCOORD"), new XAttribute("source", "#UVsArray"))
            );
            mesh.Add(eVertices);


            XElement eTriangles = new XElement("triangles", new XAttribute("count", this._triangles.Length), new XAttribute("material", "ModelMaterial"),
                new XElement("input", new XAttribute("offset", "0"), new XAttribute("semantic", "VERTEX"), new XAttribute("source", "#ModelVertices")),
               
                new XElement("p", this.GenerateTrianglesArray())
            );
            mesh.Add(eTriangles);

            root.Add(eGeometry);
        }


        private string GenerateVerticesArray()
        {
            if (_vertices.Length <= 0)
            {
                return String.Empty;
            }

            string result = _vertices[0].ToStr();

            for (int i = 1; i < _vertices.Length; i++){
                result += String.Format(" {0}", _vertices[i].ToStr());
            }

            return result;
        }

        private string GenerateNormalsArray()
        {
            if (_normals.Length <= 0)
            {
                return String.Empty;
            }

            string result = _normals[0].ToStr();

            for (int i = 1; i < _normals.Length; i++){
                result += String.Format(" {0}", _normals[i].ToStr());
            }

            return result;
        }

        private string GenerateUVsArray()
        {
            if (_uvs.Length <= 0)
            {
                return String.Empty;
            }

            string result = _uvs[0].ToStr();

            for (int i = 1; i < _uvs.Length; i++)
            {
                result += String.Format(" {0}", _uvs[i].ToStr());
            }

            return result;
        }

        private string GenerateTrianglesArray()
        {
            if (_triangles.Length <= 0)
            {
                return String.Empty;
            }

            string result = _triangles[0].ToString();

            for (int i = 1; i < _triangles.Length; i++)
            {
                result += String.Format(" {0}", _triangles[i]);
            }

            return result;
        }


        public void GenerateControllers()
        {
            if (root == null)
            {
                return;
            }

            if (_meshFile.bones.Length <= 0)
            {
                return;
            }

            XElement eSkin = new XElement("skin", new XAttribute("source", "#ModelMesh"));

            XElement eControllers = new XElement("library_controllers", 
                new XElement("controller", new XAttribute("id", "Armature_MeshData"), new XAttribute("name", "Armature"), eSkin));


            XElement eSrcJoints = new XElement("source", new XAttribute("id", "Armature_MeshData-joints"),
                new XElement("Name_array", new XAttribute("id", "Armature_MeshData-joints-array"), new XAttribute("count", _meshFile.bones.Length), GenerateBoneNamesArray()),
                new XElement("technique_common",
                    new XElement("accessor", new XAttribute("source", "#Armature_MeshData-joints-array"), new XAttribute("count", _meshFile.bones.Length), new XAttribute("stride", "1"),
                        new XElement("param", new XAttribute("name", "JOINT"), new XAttribute("type", "name"))
                    )
                )
            );

            XElement eBindPoses = new XElement("source", new XAttribute("id", "Armature_MeshData-bind_poses"),
                new XElement("float_array", new XAttribute("id", "Armature_MeshData-bind_poses-array"), new XAttribute("count", _meshFile.bones.Length*16), GenerateBoneTransformArray()),
                new XElement("technique_common",
                    new XElement("accessor", new XAttribute("source", "#Armature_MeshData-bind_poses-array"), new XAttribute("count", _meshFile.bones.Length), new XAttribute("stride", "16"),
                        new XElement("param", new XAttribute("name", "TRANSFORM"), new XAttribute("type", "float4x4"))
                    )
                )
            );

            XElement eSkinWeight = new XElement("source", new XAttribute("id", "Armature_MeshData-skin-weights"),
                new XElement("float_array", new XAttribute("id", "Armature_MeshData-skin-weights-array"), new XAttribute("count", _meshFile.vertexWeightJointsCount), GenerateSkinWeightArray()),
                new XElement("technique_common",
                    new XElement("accessor", new XAttribute("source", "#Armature_MeshData-skin-weights-array"), new XAttribute("count", _meshFile.vertexWeightJointsCount), new XAttribute("stride", "1"),
                        new XElement("param", new XAttribute("name", "WEIGHT"), new XAttribute("type", "float"))
                    )
                )
            );

            XElement eJointsDefinition = new XElement("joints",
                new XElement("input", new XAttribute("semantic", "JOINT"), new XAttribute("source", "#Armature_MeshData-joints")),
                new XElement("input", new XAttribute("semantic", "INV_BIND_MATRIX"), new XAttribute("source", "#Armature_MeshData-bind_poses"))
            );

            XElement eVertexWeights = new XElement("vertex_weights", new XAttribute("count", _meshFile.header.verticesCount),
                new XElement("input", new XAttribute("semantic", "JOINT"), new XAttribute("source", "#Armature_MeshData-joints"), new XAttribute("offset", "0")),
                new XElement("input", new XAttribute("semantic", "WEIGHT"), new XAttribute("source", "#Armature_MeshData-skin-weights"), new XAttribute("offset", "1"))
            );

            XElement eVertexCount = new XElement("vcount",
                GenerateVertexBonesCount()
            );
            XElement eVertexBonesId = new XElement("v",
                GenerateVertexBonesID()
            );

            eSkin.Add(eSrcJoints);
            eSkin.Add(eBindPoses);
            eSkin.Add(eSkinWeight);
            eSkin.Add(eJointsDefinition);
            eSkin.Add(eVertexWeights);

            eVertexWeights.Add(eVertexCount);
            eVertexWeights.Add(eVertexBonesId);

            root.Add(eControllers);
        }

        private string GenerateBoneNamesArray()
        {
            if (_meshFile.bones.Length <= 0)
            {
                return String.Empty;
            }

            string result = _meshFile.bones[0].ID.ToString();

            for (int i = 1; i < _meshFile.bones.Length; i++)
            {
                result += String.Format(" {0}", _meshFile.bones[i].ID);
            }

            return result;
        }

        private string GenerateBoneTransformArray()
        {
            if (_meshFile.bones.Length <= 0)
            {
                return String.Empty;
            }

            string result = GenerateSingleBoneTransformArray(0, false);

            for (int i = 1; i < _meshFile.bones.Length; i++)
            {
                result += String.Format("{0}", GenerateSingleBoneTransformArray(i, false));
            }

            return result;
        }

        private string GenerateSingleBoneTransformArray(int boneIndex, bool inverse = true)
        {
            if (_meshFile.bones.Length <= 0 || boneIndex < 0)
            {
                return String.Empty;
            }

            string result = String.Empty;

            if (inverse)
            {
                var matrix = Matrix.MatrixCreate(4, 4);

                for (int y = 0; y < 4; y++)
                {
                    for (int x = 0; x < 4; x++)
                    {
                        matrix[x][y] = _meshFile.bones[boneIndex].transform.data[((y + 1) * (x + 1)) - 1];
                    }
                }

                var newMatrix = Matrix.MatrixInverse(matrix);

                for (int y = 0; y < 4; y++)
                {
                    for (int x = 0; x < 4; x++)
                    {
                        result += newMatrix[x][y].ToString("0.######").Replace(",", ".") + " ";
                    }
                }
            } else
            {
                for (int i = 0; i < 16; i++)
                {
                    result += _meshFile.bones[boneIndex].transform.data[i].ToString("0.######").Replace(",", ".") + " ";
                }
            }

            return result;
        }

        private string GenerateSkinWeightArray()
        {
            if (_meshFile.bones.Length <= 0)
            {
                return String.Empty;
            }

            string result = GenerateVertexToSkinWeight(0);

            for (int i = 1; i < _meshFile.header.verticesCount; i++)
            {
                string vertexSkinWeight = GenerateVertexToSkinWeight(i);

                result += (vertexSkinWeight == String.Empty) ? String.Empty : String.Format(" {0}", vertexSkinWeight);
            }

            return result;
        }

        private string GenerateVertexToSkinWeight(int vertexIndex)
        {
            if (vertexIndex > _meshFile.header.verticesCount)
            {
                return String.Empty;
            }

            BoneWeight boneWeight = _meshFile.verticesWeights[vertexIndex];

            if (boneWeight.boneCount <= 0)
            {
                return String.Empty;
            }

            string result = boneWeight.weights[0].ToString().Replace(",", ".");

            for (int i = 1; i < boneWeight.boneCount; i++)
            {
                result += String.Format(" {0}", boneWeight.weights[i].ToString().Replace(",", "."));
            }

            return result;
        }

        private string GenerateVertexBonesCount()
        {
            string result = String.Empty;

            for (int i = 0; i < _meshFile.header.verticesCount; i++)
            {
                result += String.Format("{0} ", _meshFile.verticesWeights[i].boneCount);
            }

            return result;
        }

        private string GenerateVertexBonesID()
        {
            string result = String.Empty;

            int skinWeightIndex = 0;

            for (int i = 0; i < _meshFile.header.verticesCount; i++)
            {
                if (_meshFile.verticesWeights[i].boneCount == 0)
                {
                    continue;
                }

                for (int j = 0; j < _meshFile.verticesWeights[i].boneCount; j++)
                {
                    result += String.Format("{0} {1} ", _meshFile.verticesWeights[i].bonesId[j], skinWeightIndex);

                    skinWeightIndex++;
                }
            }

            return result;
        }


        public bool SaveToFile(string fileName)
        {
            this.GenerateHeader();

            if (root == null)
            {
                return false;
            }

            this.GenerateGeometry();
            this.GenerateMaterials();
            this.GenerateControllers();

            this.GenerateScene();

            root.Add(new XElement("scene", new XElement("instance_visual_scene", new XAttribute("url", "#Scene"))));

            _document.Add(root);

            _document.Save(fileName);

            return true;
        }

    }
}
