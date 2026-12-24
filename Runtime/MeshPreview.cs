// TushonkaMappingSDK 1.9.3, TarkovGameImport.cs. Public domain, see SDK/LICENSE.
using UnityEngine;
using UnityEngine.Rendering;
using System;
using System.Linq;
using TarkovSDK.Editor;
namespace PassagePreview {
  internal static class RuntimeMesh {
        private static Bounds Box(float[] center, float[] extent) =>
            center == null || extent == null ? new Bounds() : new Bounds(new Vector3(center[0], center[1], center[2]), new Vector3(extent[0], extent[1], extent[2]) * 2f);

        // a mesh from data read off the main thread (GameModelReader.Mesh)
        internal static void Validate(GameMeshData data) {
            if(data.VertexCount<=0 || data.Streams==null || data.Streams.Length<1 || data.Streams.Length>4 ||
               data.Attributes==null || data.Attributes.Length==0 || data.Indices==null || data.SubMeshes==null)
                throw new FormatException("Incomplete mesh "+data.Name);
            int stride=data.Wide ? 4 : 2;
            if(data.Indices.Length%stride!=0)throw new FormatException("Truncated indices "+data.Name);
            int count=data.Indices.Length/stride;
            foreach(var sub in data.SubMeshes) {
                if(sub.IndexStart<0 || sub.IndexCount<0 || sub.IndexStart>count-sub.IndexCount ||
                   sub.BaseVertex<0 || sub.FirstVertex<0 || sub.VertexCount<0 ||
                   sub.FirstVertex>data.VertexCount-sub.VertexCount)
                    throw new FormatException("Invalid section range "+data.Name);
                int end=sub.IndexStart+sub.IndexCount;
                for(int i=sub.IndexStart;i<end;i++) {
                    uint n=data.Wide ? BitConverter.ToUInt32(data.Indices,i*4) : BitConverter.ToUInt16(data.Indices,i*2);
                    if(n+(long)sub.BaseVertex>=data.VertexCount)throw new FormatException("Vertex outside mesh "+data.Name);
                }
            }
        }
        public static Mesh CreateMesh(GameMeshData data)
        {
            var flags = MeshUpdateFlags.DontRecalculateBounds;
            Validate(data);
            var mesh = new Mesh { name = data.Name, hideFlags=HideFlags.HideAndDontSave };
            mesh.SetVertexBufferParams(data.VertexCount, data.Attributes
                .Select(a => new VertexAttributeDescriptor((VertexAttribute)a.Attribute, (VertexAttributeFormat)a.Format, a.Dimension, a.Stream)).ToArray());
            if (mesh.vertexBufferCount!=data.Streams.Length) throw new FormatException("Stream count "+data.Name);
            for (int slot=0;slot<data.Streams.Length;slot++) {
                long bytes=(long)mesh.GetVertexBufferStride(slot)*data.VertexCount;
                if(data.Streams[slot]==null || bytes!=data.Streams[slot].Length)
                    throw new FormatException("Incompatible vertex layout "+data.Name+" stream "+slot);
            }
            for (int s = 0; s < data.Streams.Length; s++)
                mesh.SetVertexBufferData(data.Streams[s], 0, 0, data.Streams[s].Length, s, flags);
            int indices = data.Indices.Length / (data.Wide ? 4 : 2);
            mesh.SetIndexBufferParams(indices, data.Wide ? IndexFormat.UInt32 : IndexFormat.UInt16);
            if (data.Wide)
            {
                var u = new uint[indices];
                Buffer.BlockCopy(data.Indices, 0, u, 0, indices * 4);
                mesh.SetIndexBufferData(u, 0, 0, indices, flags);
            }
            else
            {
                var u = new ushort[indices];
                Buffer.BlockCopy(data.Indices, 0, u, 0, indices * 2);
                mesh.SetIndexBufferData(u, 0, 0, indices, flags);
            }
            mesh.subMeshCount = data.SubMeshes.Length;
            for (int i = 0; i < data.SubMeshes.Length; i++)
            {
                var sub = data.SubMeshes[i];
                mesh.SetSubMesh(i, new SubMeshDescriptor(sub.IndexStart, sub.IndexCount, sub.Topology == 1 ? MeshTopology.Triangles : (MeshTopology)sub.Topology)
                {
                    baseVertex = sub.BaseVertex,
                    firstVertex = sub.FirstVertex,
                    vertexCount = sub.VertexCount,
                    bounds = Box(sub.Center, sub.Extent),
                }, flags);
            }
            mesh.bounds = Box(data.Center, data.Extent);
            return mesh;
        }

    }
}
