// Human-created

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace vaudionativewrapper.managed
{
    /// <summary>An audio primitive defined by an arbitrary triangle mesh. Must use clockwise winding.</summary>
    public unsafe class MeshPrimitive : Primitive
    {
        /// <summary>Create a mesh primitive from a list of vertices</summary>
        public MeshPrimitive(MaterialType material, List<Vector> vertices, Vector minBounds, Vector maxBounds, Matrix transform) : this(material, vertices.ToArray(), minBounds, maxBounds, transform) { }

        /// <summary>Create a mesh primitive from an array or span of vertices</summary>
        public MeshPrimitive(MaterialType material, ReadOnlySpan<Vector> vertices, Vector minBounds, Vector maxBounds, Matrix transform)
        {
            MeshPrimitiveBindings.Create(material, in MemoryMarshal.GetReference(vertices), vertices.Length, minBounds, maxBounds, ref transform, out native).ThrowIfError();
            owns = true;
            mesh = new Mesh(MeshPrimitiveBindings.GetMesh(native));
        }

        /// <summary>Create a mesh primitive from a list of vertices, with a material per triangle (see the Mesh constructor)</summary>
        public MeshPrimitive(MaterialType material, List<Vector> vertices, List<MaterialType> triangleMaterials, Vector minBounds, Vector maxBounds, Matrix transform) : this(material, vertices.ToArray(), triangleMaterials.ToArray(), minBounds, maxBounds, transform) { }

        /// <summary>Create a mesh primitive from an array or span of vertices, with a material per triangle (see the Mesh constructor)</summary>
        public MeshPrimitive(MaterialType material, ReadOnlySpan<Vector> vertices, ReadOnlySpan<MaterialType> triangleMaterials, Vector minBounds, Vector maxBounds, Matrix transform)
        {
            Mesh.CheckTriangleMaterialCount(vertices.Length, triangleMaterials.Length);
            MeshPrimitiveBindings.CreateWithMaterials(material, in MemoryMarshal.GetReference(vertices), in MemoryMarshal.GetReference(triangleMaterials), vertices.Length, minBounds, maxBounds, ref transform, out native).ThrowIfError();
            owns = true;
            mesh = new Mesh(MeshPrimitiveBindings.GetMesh(native));
        }

        /// <summary>Create a mesh primitive that shares geometry with a Mesh. The BVH is built once in the Mesh and reused by every instance.</summary>
        public MeshPrimitive(MaterialType material, Mesh mesh, Matrix transform)
        {
            if (mesh == null)
                throw new ArgumentNullException(nameof(mesh));

            MeshPrimitiveBindings.CreatePrimitiveFromMesh(material, mesh.native, ref transform, out native).ThrowIfError();
            owns = true;
            this.mesh = mesh;
        }

        /// <summary>The underlying mesh used by this primitive.</summary>
        public Mesh mesh { get; }

        /// <summary>The material used for permeating through this primitive's mesh's interior. Changing this will affect every primitive that uses the same underlying <see cref="Mesh">. Set to MaterialType.Air (default) to use each MeshPrimitive's material</summary>
        public MaterialType PermeationMaterial
        {
            get => MeshPrimitiveBindings.GetPermeationMaterial(native);
            set => MeshPrimitiveBindings.SetPermeationMaterial(native, value).ThrowIfError();
        }

        /// <summary>Can contain scale, rotation and translation components</summary>
        public Matrix transform
        {
            get => *MeshPrimitiveBindings.GetTransform(native);
            set => MeshPrimitiveBindings.SetTransform(native, ref value).ThrowIfError();
        }

        protected override VAResult DestroyNative(IntPtr native) => MeshPrimitiveBindings.Destroy(native);

        protected override string DebugInfo => $"material={material}, UseFlatTransmission={UseFlatTransmission}";
    }
}
