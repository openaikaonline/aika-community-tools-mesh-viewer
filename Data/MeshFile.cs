using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Mesh_Viewer.Data
{
    public static class MeshFile
    {
        public static MeshFileStruct FromFile(string fileName)
        {
            MeshFileStruct meshFile = new MeshFileStruct();
            meshFile.header.magic = -1;

            if (!File.Exists(fileName))
            {
                return meshFile;
            }

            FileStream fileStream = new FileStream(fileName, FileMode.Open);

            using (BinaryReader reader = new BinaryReader(fileStream))
            {
                meshFile.header.magic = reader.ReadInt32();
                meshFile.header.notUsed_0 = reader.ReadInt32();
                meshFile.header.chunkKey = reader.ReadInt32();
                meshFile.header.Unknow_0 = reader.ReadInt32();
                meshFile.header.chunkSize = reader.ReadInt32();
                meshFile.header.Unknow_1 = reader.ReadInt32();
                meshFile.header.bonesCount = reader.ReadInt32();
                meshFile.header.verticesCount = reader.ReadInt32();
                meshFile.header.trianglesCount = (reader.ReadInt32() / 3);

                meshFile.bones = new Bone[meshFile.header.bonesCount];
                meshFile.vertices = new Vector3[meshFile.header.verticesCount];
                meshFile.normals = new Vector3[meshFile.header.verticesCount];
                meshFile.uvs = new Vector2[meshFile.header.verticesCount];

                meshFile.triangles = new int[meshFile.header.trianglesCount*3];

                meshFile.verticesWeights = new BoneWeight[meshFile.header.verticesCount];

                /*for (int i = 0; i < meshFile.header.bonesCount; i++)
                {
                    Bone bone = new Bone();

                    bone.transform.data = new float[4, 4];

                    for (int y = 0; y < 4; y++)
                    {
                        for (int x = 0; x < 4; x++)
                        {
                            bone.transform.data[x,y] = reader.ReadSingle();
                        }
                    }

                    meshFile.bones[i] = bone;
                }*/
                for (int i = 0; i < meshFile.header.bonesCount; i++)
                {
                    Bone bone = new Bone();

                    bone.transform.data = new float[16];

                    for (int j = 0; j < 16; j++)
                    {
                            bone.transform.data[j] = reader.ReadSingle();
                    }

                    meshFile.bones[i] = bone;
                }

                for (int i = 0; i < meshFile.header.bonesCount; i++)
                {
                    meshFile.bones[i].ID = reader.ReadInt32();
                }

                meshFile.vertexWeightJointsCount = 0;

                for (int i = 0; i < meshFile.header.verticesCount; i++)
                {
                    float verticeX = reader.ReadSingle();
                    float verticeY = reader.ReadSingle();
                    float verticeZ = reader.ReadSingle();

                    meshFile.vertices[i] = new Vector3(verticeX, verticeY, verticeZ);
                    meshFile.verticesWeights[i] = new BoneWeight();

                    int boneCount = 0;

                    if (meshFile.header.chunkSize == 48)
                    {
                        meshFile.verticesWeights[i].weights[0] = reader.ReadSingle();

                        boneCount += (meshFile.verticesWeights[i].weights[0] > 0) ? 1 : 0;
                    }

                    if (meshFile.header.chunkSize >= 44)
                    {
                        meshFile.verticesWeights[i].weights[1] = reader.ReadSingle();

                        boneCount += (meshFile.verticesWeights[i].weights[1] > 0) ? 1 : 0;
                    }

                    if (meshFile.header.chunkSize != 36)
                    {
                        meshFile.verticesWeights[i].weights[2] = reader.ReadSingle();

                        boneCount += (meshFile.verticesWeights[i].weights[1] > 0) ? 1 : 0;
                    }

                    for(int j = 0; j < 4; j++)
                    {
                        meshFile.verticesWeights[i].bonesId[j] = reader.ReadByte();
                    }

                    if (meshFile.verticesWeights[i].bonesId[3] > 0)
                    {
                        meshFile.verticesWeights[i].weights[3] = 1.0f;
                        boneCount += (meshFile.verticesWeights[i].weights[1] > 0) ? 1 : 0;
                    }

                    meshFile.verticesWeights[i].boneCount = boneCount;
                    meshFile.vertexWeightJointsCount += boneCount;

                    meshFile.normals[i] = new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
                    meshFile.uvs[i] = new Vector2(reader.ReadSingle(), (reader.ReadSingle()) - 1);
                }

                int triangleIndex = 0;

                for (int i = 0; i < meshFile.header.trianglesCount; i++)
                {
                    meshFile.triangles[triangleIndex] = reader.ReadInt16();
                    meshFile.triangles[triangleIndex + 1] = reader.ReadInt16();
                    meshFile.triangles[triangleIndex + 2] = reader.ReadInt16();

                    triangleIndex += 3;
                }

                return meshFile;
            }
        }
    }

    public struct MeshFileStruct
    {
        public MeshFileHeaderStruct header;
        public Bone[] bones;
        public Vector3[] vertices;
        public Vector3[] normals;
        public Vector2[] uvs;
        public int[] triangles;
        public BoneWeight[] verticesWeights;

        public int vertexWeightJointsCount;
    }

    public struct MeshFileHeaderStruct
    {
        public long magic;
        public long notUsed_0;
        public long chunkKey;
        public long Unknow_0;
        public long chunkSize;
        public long Unknow_1;
        public long bonesCount;
        public long verticesCount;
        public long trianglesCount;
    }

    public struct BoneTransform
    {
        //public float[,] data;
        public float[] data;
    }

    public struct Bone
    {
        public long ID;
        public BoneTransform transform;
    }

    public class BoneWeight
    {
        public int boneCount;
        public byte[] bonesId;
        public float[] weights;

        public BoneWeight()
        {
            boneCount = 0;
            bonesId = new byte[4];
            weights = new float[4];
        }
    }
}
