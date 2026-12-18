// Human-created

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace vaudionativewrapper.managed
{
    /// <summary>A triangulated mesh that is built once and can be shared across multiple MeshPrimitive instances. Must use clockwise winding.</summary>
    public class Mesh
    {
        public IntPtr native;

        // False for a mesh created internally by a vertex MeshPrimitive, which is freed automatically once every MeshPrimitive using it has been destroyed
        readonly bool owns;

        /// <summary>Create a mesh from a list of vertices</summary>
        public Mesh(List<Vector> vertices, Vector minBounds, Vector maxBounds) : this(vertices.ToArray(), minBounds, maxBounds) { }

        /// <summary>Create a mesh from an array or span of vertices</summary>
        public Mesh(ReadOnlySpan<Vector> vertices, Vector minBounds, Vector maxBounds)
        {
            MeshBindings.Create(in MemoryMarshal.GetReference(vertices), vertices.Length, minBounds, maxBounds, out native).ThrowIfError();
            owns = true;
        }

        /// <summary>Create a mesh from a list of vertices, with a material per triangle. Triangle materials can't be changed after creation</summary>
        public Mesh(List<Vector> vertices, List<MaterialType> triangleMaterials, Vector minBounds, Vector maxBounds) : this(vertices.ToArray(), triangleMaterials.ToArray(), minBounds, maxBounds) { }

        /// <summary>Create a mesh from an array or span of vertices, with a material per triangle. Triangle materials can't be changed after creation</summary>
        public Mesh(ReadOnlySpan<Vector> vertices, ReadOnlySpan<MaterialType> triangleMaterials, Vector minBounds, Vector maxBounds)
        {
            CheckTriangleMaterialCount(vertices.Length, triangleMaterials.Length);
            MeshBindings.CreateWithMaterials(in MemoryMarshal.GetReference(vertices), in MemoryMarshal.GetReference(triangleMaterials), vertices.Length, minBounds, maxBounds, out native).ThrowIfError();
            owns = true;
        }

        internal Mesh(IntPtr native)
        {
            this.native = native;
        }

        // The native API reads one material per triangle, so a shorter array would read out of bounds
        internal static void CheckTriangleMaterialCount(int vertexCount, int materialCount)
        {
            if (materialCount != vertexCount / 3)
                throw new ArgumentException($"Expected one material per triangle ({vertexCount / 3}), got {materialCount}");
        }

        /// <summary>Build the BVH for a list of vertices ahead of time, to be cached and passed to SetBVHData later. This can be called from any thread.</summary>
        public static byte[] CreateBVHData(ReadOnlySpan<Vector> vertices)
        {
            MeshBindings.CreateBVHData(in MemoryMarshal.GetReference(vertices), vertices.Length, out var data).ThrowIfError();

            try
            {
                var result = new byte[data.size];
                Marshal.Copy(data.data, result, 0, data.size);
                return result;
            }
            finally
            {
                MeshBindings.FreeBVHData(ref data);
            }
        }

        /// <summary>Set data from CreateBVHData to prevent building the BVH again from scratch. This reduces preparation thread time when adding new meshes to a World. Must be called before a MeshPrimitive that uses this mesh is added to a World. The data is copied internally, so you can free it after calling this function.</summary>
        public void SetBVHData(ReadOnlySpan<byte> data) => MeshBindings.SetBVHData(native, in MemoryMarshal.GetReference(data), data.Length).ThrowIfError();

        /// <summary>The material used for permeating through this mesh's interior, for every MeshPrimitive using it. Set to MaterialType.Air (default) to use each MeshPrimitive's material. Flat transmission always uses the material of the triangle that was hit</summary>
        public MaterialType permeationMaterial
        {
            get => MeshBindings.GetPermeationMaterial(native);
            set => MeshBindings.SetPermeationMaterial(native, value).ThrowIfError();
        }

        /// <summary>Destroy the native mesh. If a world's background threads are still using it, it is freed automatically once they finish.<br/>
        /// Returns <see cref="VAResult.ErrorInUse"/> if a MeshPrimitive using this mesh has not been destroyed yet.<br/>
        /// Does nothing for a mesh returned by <see cref="MeshPrimitive.mesh"/> on a MeshPrimitive created from vertices, as it's freed automatically once every MeshPrimitive using it has been destroyed.</summary>
        public VAResult Destroy()
        {
            if (!owns || native == IntPtr.Zero)
                return VAResult.Success;

            var result = MeshBindings.Destroy(native);

            if (result == VAResult.Success)
                native = IntPtr.Zero;

            return result;
        }

        ~Mesh()
        {
            if (owns && native != IntPtr.Zero)
                LogSettings.Warn("Mesh was garbage collected without calling Destroy() first.");
        }
    }
}
