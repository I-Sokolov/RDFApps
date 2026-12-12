using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using System.Linq;
using System.Xml.Linq;

#if _WIN64
		using int_t = System.Int64;
#else
		using int_t = System.Int32;
#endif

namespace RDF
{
	///	<summary>
	///	ENGINE FORMAT SPECIFICATION
	///	</summary>
	public class FORMAT
	{
		//	control precision / data size
		///	<summary></summary>
		public const Int64 SIZE_VERTEX_DOUBLE = (1<<2);      //	Vertex items returned as double (8 byte/64 bit) else - as float (4 byte/32 bit)
		///	<summary></summary>
		public const Int64 SIZE_INDEX_INT64 = (1<<3);        //	Index items returned as int64_t (8 byte/64 bit) (only available in 64 bit mode) - else as int32_t (4 byte/32 bit)

		//	control vertex data
		///	<summary>Vertex contains 3D point info</summary>
		public const Int64 VERTEX_POINT = (1<<4);
		///	<summary>Vertex contains normal info</summary>
		public const Int64 VERTEX_NORMAL = (1<<5);
		///	<summary>Vertex contains first 2D texture info</summary>
		public const Int64 VERTEX_TEXTURE_UV = (1<<6);
		///	<summary>Vertex does contain tangent vector for first texture</summary>
		public const Int64 VERTEX_TEXTURE_TANGENT = (1<<28);
		///	<summary>Vertex does contain binormal vector for first texture</summary>
		public const Int64 VERTEX_TEXTURE_BINORMAL = (1<<29);
		///	<summary>Vertex contains second 2D texture info</summary>
		public const Int64 VERTEX_TEXTURE2_UV = (1<<7);
		///	<summary>Vertex does contain tangent vector for second texture (only 64 bit platform)</summary>
		public const Int64 VERTEX_TEXTURE2_TANGENT = (1<<30);
		///	<summary>Vertex does contain binormal vector for second texture (only 64 bit platform)</summary>
		public const Int64 VERTEX_TEXTURE2_BINORMAL = (1<<31);
		///	<summary>Vertex does contain Ambient color information</summary>
		public const Int64 VERTEX_COLOR_AMBIENT = (1<<24);
		///	<summary>Vertex does contain Diffuse color information</summary>
		public const Int64 VERTEX_COLOR_DIFFUSE = (1<<25);
		///	<summary>Vertex does contain Emissive color information</summary>
		public const Int64 VERTEX_COLOR_EMISSIVE = (1<<26);
		///	<summary>Vertex does contain Specular color information</summary>
		public const Int64 VERTEX_COLOR_SPECULAR = (1<<27);
		//	control CalculateInstance behaviour
		///	<summary>Object form triangles are exported (effective if instance contains faces and/or solids)(triangulated surface representation)</summary>
		public const Int64 EXPORT_TRIANGLES = (1<<8);
		///	<summary>Object polygon lines are exported (effective if instance contains line representations)</summary>
		public const Int64 EXPORT_LINES = (1<<9);
		///	<summary>Object points are exported (effective if instance contains point representations)</summary>
		public const Int64 EXPORT_POINTS = (1<<10);
		///	<summary>Object face polygon lines (dense wireframe) are exported (requires FORMAT_FLAG_CONTAINS_TRIANGLES)</summary>
		public const Int64 EXPORT_FACE_POLYGONS = (1<<12);
		///	<summary>Object conceptual face polygon lines (wireframe) are exported </summary>
		public const Int64 EXPORT_CONCEPTUAL_FACE_POLYGONS = (1<<13);
		///	<summary>Polygon lines (wireframe) exported as tuples (edges) - else as list (loop)</summary>
		public const Int64 EXPORT_POLYGONS_AS_TUPLES = (1<<14);
		///	<summary>Normal's are exported to be in line with the original semantic form description (orthogonal to conceptual face, could be non orthogonal to the planar face or triangle) - else all normal vectors of triangles are transformed orthogonal to the planar face or triangle they belong to</summary>
		public const Int64 EXPORT_ADVANCED_NORMALS = (1<<15);
		///	<summary>Where possible DirectX compatibility is given to exported data. Unsets FORMAT_FLAG_OPENGL, FORMAT_FLAG_VERSION_0001, FORMAT_FLAG_VERSION_0010</summary>
		public const Int64 EXPORT_DIRECTX = (1<<16);
		///	<summary>Where possible OpenGL compatibility is given to exported data. Unsets FORMAT_FLAG_DIRECTX. Sets FORMAT_FLAG_VERSION_0001, FORMAT_FLAG_VERSION_0010</summary>
		public const Int64 EXPORT_OPENGL = (1<<17);
		///	<summary>Every face has exactly one opposite face (normally both index and vertex array are doubled in size)</summary>
		public const Int64 EXPORT_DOUBLE_SIDED = (1<<18);
		///	<summary>Opposite Triangle Rotation (RHS as expected by OpenGL) - else  Standard Triangle Rotation (LHS as expected by DirectX)</summary>
		public const Int64 EXPORT_VERSION_0001 = (1<<20);
		///	<summary>X, Y, Z (nX, nY, nZ) formatted as , i.e. X, -Z, Y (nX, -nZ, nY) considering internal concepts (OpenGL) - else X, Y, Z (nX, nY, nZ) formatted as considering internal concepts</summary>
		public const Int64 EXPORT_VERSION_0010 = (1<<21);
		public const Int64 EXPORT_VERSION_0100 = (1<<22);
		public const Int64 EXPORT_VERSION_1000 = (1<<23);
	}

	///	<summary>
	///	Color pack/unpack conversion methods
	///	</summary>
	public class COLOR
	{
		///	<summary> get color from its components in range 0..255 </summary>
		public static UInt32 RGBW255(byte r, byte g, byte b, byte w) { return (UInt32) r << 24 | (UInt32) g << 16 | (UInt32) b << 8 | (UInt32) w; }

		///	<summary>get color from its components in range 0..1</summary>
		public static UInt32 RGBW(double r, double g, double b, double w) { return RGBW255((byte) (r * 255), (byte) (g * 255), (byte) (b * 255), (byte) (w * 255)); }

		///	<summary>get color red component in range 0..255</summary>
		public static byte GET_R255(UInt32 clr) { return (byte) ((clr >> 24) & 0xFF); }

		///	<summary>get color green component in range 0..255</summary>
		public static byte GET_G255(UInt32 clr) { return (byte) ((clr >> 16) & 0xFF); }

		///	<summary>get color blue component in range 0..255</summary>
		public static byte GET_B255(UInt32 clr) { return (byte) ((clr >> 8) & 0xFF); }

		///	<summary>get color transparency in range 0..255</summary>
		public static byte GET_W255(UInt32 clr) { return (byte) (clr & 0xFF); }

		///	<summary>get color red component in range 0..1</summary>
		public static double GET_R(UInt32 clr) { return GET_R255(clr) / 255.0; }

		///	<summary>get color green component in range 0..1</summary>
		public static double GET_G(UInt32 clr) { return GET_G255(clr) / 255.0; }

		///	<summary>get color blue component in range 0..1</summary>
		public static double GET_B(UInt32 clr) { return GET_B255(clr) / 255.0; }

		///	<summary>get color transparency in range 0..1</summary>
		public static double GET_W(UInt32 clr) { return GET_W255(clr) / 255.0; }

		///	<summary>get color from array of 4 components in range 0..255</summary>
		public static UInt32 RGBW255(byte[] r) { return RGBW255(r[0], r[1], r[2], r[3]); }

		///	<summary>get color from array of 4 components in range 0..1</summary>
		public static UInt32 RGBW(double[] r) { return RGBW(r[0], r[1], r[2], r[3]); }

		///	<summary>get color components in range 0..255 to array of 4 elements</summary>
		public static byte[] GET_COMPONENTS255(UInt32 clr)
		{
			var	r = new byte[4];
			r[0] = GET_R255(clr);
			r[1] = GET_G255(clr);
			r[2] = GET_B255(clr);
			r[3] = GET_W255(clr);
			return	r;
		}

		///	<summary>get color components in range 0..1 to array of 4 elements</summary>
		public static double[] GET_COMPONENTS(UInt32 clr)
		{
			var	r = new double[4];
			r[0] = GET_R(clr);
			r[1] = GET_G(clr);
			r[2] = GET_B(clr);
			r[3] = GET_W(clr);
			return	r;
		}
	}//COLOR

	public enum enum_express_declaration : byte
	{
		__NONE						= 0,
		__ENTITY					= 1,
		__ENUM						= 2,
		__SELECT					= 3,
		__DEFINED_TYPE				= 4,
		__FUNCTION					= 5,
		__PROCEDURE					= 6,
		__GLOBAL_RULE				= 7,
		__WHERE_RULE				= 8
	};

	public enum enum_express_data_type : byte
	{
		__NONE						= 0,					//	attribute type is unknown here but it may be defined by referenced domain entity
		__BINARY					= 1,
		__BINARY_32					= 2,
		__BOOLEAN					= 3,
		__ENUMERATION				= 4,
		__INTEGER					= 5,
		__LOGICAL					= 6,
		__NUMBER					= 7,
		__REAL						= 8,
		__SELECT					= 9,
		__STRING					= 10,
		__GENERIC					= 11
	};

	public enum enum_express_aggr : byte
	{
		__NONE						= 0,
		__ARRAY						= 1,
		__BAG						= 2,
		__LIST						= 3,
		__SET						= 4,
		__AGGREGATE					= 5						//	generic aggregate
	};

	public enum enum_validation_type : System.UInt64
	{
		__NONE						= 0,
		__KNOWN_ENTITY				= 1 << 0,				//  entity is defined in the schema
		__NO_OF_ARGUMENTS			= 1 << 1,				//	number of arguments
		__ARGUMENT_EXPRESS_TYPE		= 1 << 2,				//	argument value is correct entity, defined type or enumeration value
		__ARGUMENT_PRIM_TYPE		= 1 << 3,				//	argument value has correct primitive type
		__REQUIRED_ARGUMENTS		= 1 << 4,				//	non-optional arguments values are provided
		__ARRGEGATION_EXPECTED		= 1 << 5,				//	aggregation is provided when expected
		__AGGREGATION_NOT_EXPECTED	= 1 << 6,   			//	aggregation is not used when not expected
		__AGGREGATION_SIZE			= 1 << 7,   			//	aggregation size
		__AGGREGATION_UNIQUE		= 1 << 8,				//	elements in aggregations are unique when required
		__COMPLEX_INSTANCE			= 1 << 9,				//	complex instances contains full parent chains
		__REFERENCE_EXISTS			= 1 << 10,				//	referenced instance exists
		__ABSTRACT_ENTITY			= 1 << 11,  			//	abstract entity should not instantiate
		__WHERE_RULE				= 1 << 12,  			//	where-rule check
		__UNIQUE_RULE				= 1 << 13,				//	unique-rule check
		__STAR_USAGE				= 1 << 14,  			//	* must be used for and only for derived attributes
		__CALL_ARGUMENT				= 1 << 15,  			//	validateModel / validateInstance function argument should be model / instance
		__INVALID_TEXT_LITERAL		= 1 << 16,				//	invalid text literal string
		__INTERNAL_ERROR			= ((UInt64)1) << 63   	//	unspecified error
	};

	public enum enum_validation_status : byte
	{
		__NONE						= 0,
		__COMPLETE_ALL				= 1,					//	all issues proceed
		__COMPLETE_NOT_ALL			= 2,					//	completed but some issues were excluded by option settings
		__TIME_EXCEED				= 3,					//	validation was finished because of reach time limit
		__COUNT_EXCEED				= 4						//	validation was finished because of reach of issue's numbers limit
	};

	public class IFCEngine
	{
		public const int sdaiTYPE			 = 0;			//	C++ API generator specific

		public const int_t flagbit0			 = 1;			//	2^^0    0000.0000..0000.0001
		public const int_t flagbit1			 = 2;			//	2^^1    0000.0000..0000.0010
		public const int_t flagbit2			 = 4;			//	2^^2    0000.0000..0000.0100
		public const int_t flagbit3			 = 8;			//	2^^3    0000.0000..0000.1000
		public const int_t flagbit4			 = 16;			//	2^^4    0000.0000..0001.0000
		public const int_t flagbit5			 = 32;			//	2^^5    0000.0000..0010.0000
		public const int_t flagbit6			 = 64;			//	2^^6    0000.0000..0100.0000
		public const int_t flagbit7			 = 128;			//	2^^7    0000.0000..1000.0000
		public const int_t flagbit8			 = 256;			//	2^^8    0000.0001..0000.0000
		public const int_t flagbit9			 = 512;			//	2^^9    0000.0010..0000.0000
		public const int_t flagbit10		 = 1024;		//	2^^10   0000.0100..0000.0000
		public const int_t flagbit11		 = 2048;		//	2^^11   0000.1000..0000.0000
		public const int_t flagbit12		 = 4096;		//	2^^12   0001.0000..0000.0000
		public const int_t flagbit13		 = 8192;		//	2^^13   0010.0000..0000.0000
		public const int_t flagbit14		 = 16384;		//	2^^14   0100.0000..0000.0000
		public const int_t flagbit15		 = 32768;		//	2^^15   1000.0000..0000.0000

		public const int_t sdaiADB           = 1;
		public const int_t sdaiAGGR          = sdaiADB + 1;
		public const int_t sdaiBINARY        = sdaiAGGR + 1;
		public const int_t sdaiBOOLEAN       = sdaiBINARY + 1;
		public const int_t sdaiENUM          = sdaiBOOLEAN + 1;
		public const int_t sdaiINSTANCE      = sdaiENUM + 1;
		public const int_t sdaiINTEGER       = sdaiINSTANCE + 1;
		public const int_t sdaiLOGICAL       = sdaiINTEGER + 1;
		public const int_t sdaiREAL          = sdaiLOGICAL + 1;
		public const int_t sdaiSTRING        = sdaiREAL + 1;
		public const int_t sdaiUNICODE       = sdaiSTRING + 1;
		public const int_t sdaiEXPRESSSTRING = sdaiUNICODE + 1;
		public const int_t engiGLOBALID      = sdaiEXPRESSSTRING + 1;

#if LINUX
		public const string libifcengine = @"libifcengine.so";		//	Linux shared library
#else
		public const string libifcengine = @"ifcengine.dll";		//	Windows DLL
#endif

		//
		//  Instance Header API Calls
		//

		/// <summary>
		///		SetSPFFHeader                                           (https://rdf.bg/ifcdoc/index.html?topic=SetSPFFHeader&lang=CS64)
		///
		///	This call is an aggregate of several SetSPFFHeaderItem calls. In several cases the header can be set easily with this call. In case an argument is zero, this argument will not be updated, i.e. it will not be filled with 0.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "SetSPFFHeader")]
		public static extern void SetSPFFHeader(int_t model, string description, string implementationLevel, string name, string timeStamp, string author, string organization, string preprocessorVersion, string originatingSystem, string authorization, string fileSchema);

		[DllImport(libifcengine, EntryPoint = "SetSPFFHeader")]
		public static extern void SetSPFFHeader(int_t model, byte[] description, byte[] implementationLevel, byte[] name, byte[] timeStamp, byte[] author, byte[] organization, byte[] preprocessorVersion, byte[] originatingSystem, byte[] authorization, byte[] fileSchema);

		/// <summary>
		///		SetSPFFHeaderItem                                       (https://rdf.bg/ifcdoc/index.html?topic=SetSPFFHeaderItem&lang=CS64)
		///
		///	This call can be used to write a specific header item, the source code example is larger to show and explain how this call can be used.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "SetSPFFHeaderItem")]
		public static extern int_t SetSPFFHeaderItem(int_t model, int_t itemIndex, int_t itemSubIndex, int_t valueType, string value);

		[DllImport(libifcengine, EntryPoint = "SetSPFFHeaderItem")]
		public static extern int_t SetSPFFHeaderItem(int_t model, int_t itemIndex, int_t itemSubIndex, int_t valueType, byte[] value);

		/// <summary>
		///		GetSPFFHeaderItem                                       (https://rdf.bg/ifcdoc/index.html?topic=GetSPFFHeaderItem&lang=CS64)
		///
		///	This call can be used to read a specific header item, the source code example is larger to show and explain how this call can be used.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "GetSPFFHeaderItem")]
		public static extern int_t GetSPFFHeaderItem(int_t model, int_t itemIndex, int_t itemSubIndex, int_t valueType, out IntPtr value);

		/// <summary>
		///		GetDateTime                                             (https://rdf.bg/ifcdoc/index.html?topic=GetDateTime&lang=CS64)
		///
		///	Returns an current date and time according to ISO 8601 without time zone, i.e. formatted as '2099-12-31T23:59:59'.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "GetDateTime")]
		public static extern IntPtr GetDateTime(int_t model, out IntPtr dateTimeStamp);

		public static string GetDateTime(int_t model)
		{
			IntPtr dateTimeStamp = IntPtr.Zero;
			GetDateTime(model, out dateTimeStamp);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(dateTimeStamp) ?? string.Empty;
		}

		/// <summary>
		///		GetDateTimeW                                            (https://rdf.bg/ifcdoc/index.html?topic=GetDateTimeW&lang=CS64)
		///
		///	Returns an current date and time according to ISO 8601 without time zone, i.e. formatted as '2099-12-31T23:59:59'.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "GetDateTimeW")]
		public static extern IntPtr GetDateTimeW(int_t model, out IntPtr dateTimeStamp);

		public static string GetDateTimeW(int_t model)
		{
			IntPtr dateTimeStamp = IntPtr.Zero;
			GetDateTimeW(model, out dateTimeStamp);
			return System.Runtime.InteropServices.Marshal.PtrToStringUni(dateTimeStamp) ?? string.Empty;
		}

		/// <summary>
		///		GetLibraryIdentifier                                    (https://rdf.bg/ifcdoc/index.html?topic=GetLibraryIdentifier&lang=CS64)
		///
		///	Returns an identifier for the current instance of this library including date stamp and revision number.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "GetLibraryIdentifier")]
		public static extern IntPtr GetLibraryIdentifier(out IntPtr libraryIdentifier);

		public static string GetLibraryIdentifier()
		{
			IntPtr libraryIdentifier = IntPtr.Zero;
			GetLibraryIdentifier(out libraryIdentifier);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(libraryIdentifier) ?? string.Empty;
		}

		/// <summary>
		///		GetLibraryIdentifierW                                   (https://rdf.bg/ifcdoc/index.html?topic=GetLibraryIdentifierW&lang=CS64)
		///
		///	Returns an identifier for the current instance of this library including date stamp and revision number.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "GetLibraryIdentifierW")]
		public static extern IntPtr GetLibraryIdentifierW(out IntPtr libraryIdentifier);

		public static string GetLibraryIdentifierW()
		{
			IntPtr libraryIdentifier = IntPtr.Zero;
			GetLibraryIdentifierW(out libraryIdentifier);
			return System.Runtime.InteropServices.Marshal.PtrToStringUni(libraryIdentifier) ?? string.Empty;
		}

		/// <summary>
		///		GetSchemaName                                           (https://rdf.bg/ifcdoc/index.html?topic=GetSchemaName&lang=CS64)
		///
		///	Returns the value as defined by SCHEMA in the loaded EXPRESS schema.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "GetSchemaName")]
		public static extern IntPtr GetSchemaName(int_t model, out IntPtr schemaName);

		public static string GetSchemaName(int_t model)
		{
			IntPtr schemaName = IntPtr.Zero;
			GetSchemaName(model, out schemaName);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(schemaName) ?? string.Empty;
		}

		/// <summary>
		///		GetSchemaNameW                                          (https://rdf.bg/ifcdoc/index.html?topic=GetSchemaNameW&lang=CS64)
		///
		///	Returns the value as defined by SCHEMA in the loaded EXPRESS schema.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "GetSchemaNameW")]
		public static extern IntPtr GetSchemaNameW(int_t model, out IntPtr schemaName);

		public static string GetSchemaNameW(int_t model)
		{
			IntPtr schemaName = IntPtr.Zero;
			GetSchemaNameW(model, out schemaName);
			return System.Runtime.InteropServices.Marshal.PtrToStringUni(schemaName) ?? string.Empty;
		}

		/// <summary>
		///		engiSetMappingSupport                                   (https://rdf.bg/ifcdoc/index.html?topic=engiSetMappingSupport&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiSetMappingSupport")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiSetMappingSupport(int_t entity, [param: MarshalAs(UnmanagedType.U1)] bool enable);

		/// <summary>
		///		engiGetMappingSupport                                   (https://rdf.bg/ifcdoc/index.html?topic=engiGetMappingSupport&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetMappingSupport")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiGetMappingSupport(int_t entity);

		//
		//  File IO API Calls
		//

		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		public delegate Int64 ReadCallBackFunction(IntPtr value);

		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		public delegate void WriteCallBackFunction(IntPtr value, Int64 size);

		/// <summary>
		///		sdaiCreateModelBN                                       (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateModelBN&lang=CS64)
		///
		///	This function creates and empty model (we expect with a schema file given).
		///	Attributes repository and fileName will be ignored, they are their because of backward compatibility.
		///	A handle to the model will be returned, or 0 in case something went wrong.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateModelBN")]
		public static extern int_t sdaiCreateModelBN(int_t repository, string fileName, string schemaName);

		[DllImport(libifcengine, EntryPoint = "sdaiCreateModelBN")]
		public static extern int_t sdaiCreateModelBN(int_t repository, string fileName, byte[] schemaName);

		[DllImport(libifcengine, EntryPoint = "sdaiCreateModelBN")]
		public static extern int_t sdaiCreateModelBN(int_t repository, byte[] fileName, string schemaName);

		[DllImport(libifcengine, EntryPoint = "sdaiCreateModelBN")]
		public static extern int_t sdaiCreateModelBN(int_t repository, byte[] fileName, byte[] schemaName);

		public static int_t sdaiCreateModelBN(int_t repository, string schemaName)
		{
			int_t model = RDF.IFCEngine.sdaiCreateModelBN(repository, string.Empty, schemaName);

			//	HEADER;
			//	FILE_DESCRIPTION(('ViewDefinition [ReferenceView]'), '2;1');
			//	FILE_NAME('Header example.ifc', '2099-12-31T23:59:59', ('Peter Bonsma'), ('RDF Ltd.'), 'IFC Engine Library, revision 9999, 2099-12-31T23:59:59', 'Company - Application - 1.0.0.0', 'none');
			//	FILE_SCHEMA(('IFC4X3_ADD2'));
			//	ENDSEC;

			//  set Description
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 0, 0, RDF.IFCEngine.sdaiSTRING, "ViewDefinition [ReferenceView]");

			//  set Implementation Level
			RDF.IFCEngine.SetSPFFHeaderItem(model, 1, 0, RDF.IFCEngine.sdaiSTRING, "2;1");

			//  set Name
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 2, 0, RDF.IFCEngine.sdaiSTRING, "Header example.ifc");

			//  set Time Stamp
			RDF.IFCEngine.SetSPFFHeaderItem(model, 3, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetDateTime(model));		//	'2099-12-31T23:59:59'

			//  set Author
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 4, 0, RDF.IFCEngine.sdaiSTRING, "Peter Bonsma");

			//  set Organization
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 5, 0, RDF.IFCEngine.sdaiSTRING, "RDF Ltd.");

			//	set Preprocessor Version
			RDF.IFCEngine.SetSPFFHeaderItem(model, 6, 0, RDF.IFCEngine.sdaiSTRING, GetLibraryIdentifier());					//	'IFC Engine Library, revision 9999, 2099-12-31T23:59:59'

			//  set Originating System
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 7, 0, RDF.IFCEngine.sdaiSTRING, "Company - Application - 1.0.0.0");

			//  set Authorization
			RDF.IFCEngine.SetSPFFHeaderItem(model, 8, 0, RDF.IFCEngine.sdaiSTRING, "none");

			//	set File Schema
			RDF.IFCEngine.SetSPFFHeaderItem(model, 9, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetSchemaName(model));		//	'IFC4X3_ADD2'

			return model;
		}

		public static int_t sdaiCreateModelBN(int_t repository, byte[] schemaName)
		{
			int_t model = RDF.IFCEngine.sdaiCreateModelBN(repository, string.Empty, schemaName);

			//	HEADER;
			//	FILE_DESCRIPTION(('ViewDefinition [ReferenceView]'), '2;1');
			//	FILE_NAME('Header example.ifc', '2099-12-31T23:59:59', ('Peter Bonsma'), ('RDF Ltd.'), 'IFC Engine Library, revision 9999, 2099-12-31T23:59:59', 'Company - Application - 1.0.0.0', 'none');
			//	FILE_SCHEMA(('IFC4X3_ADD2'));
			//	ENDSEC;

			//  set Description
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 0, 0, RDF.IFCEngine.sdaiSTRING, "ViewDefinition [ReferenceView]");

			//  set Implementation Level
			RDF.IFCEngine.SetSPFFHeaderItem(model, 1, 0, RDF.IFCEngine.sdaiSTRING, "2;1");

			//  set Name
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 2, 0, RDF.IFCEngine.sdaiSTRING, "Header example.ifc");

			//  set Time Stamp
			RDF.IFCEngine.SetSPFFHeaderItem(model, 3, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetDateTime(model));		//	'2099-12-31T23:59:59'

			//  set Author
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 4, 0, RDF.IFCEngine.sdaiSTRING, "Peter Bonsma");

			//  set Organization
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 5, 0, RDF.IFCEngine.sdaiSTRING, "RDF Ltd.");

			//	set Preprocessor Version
			RDF.IFCEngine.SetSPFFHeaderItem(model, 6, 0, RDF.IFCEngine.sdaiSTRING, GetLibraryIdentifier());					//	'IFC Engine Library, revision 9999, 2099-12-31T23:59:59'

			//  set Originating System
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 7, 0, RDF.IFCEngine.sdaiSTRING, "Company - Application - 1.0.0.0");

			//  set Authorization
			RDF.IFCEngine.SetSPFFHeaderItem(model, 8, 0, RDF.IFCEngine.sdaiSTRING, "none");

			//	set File Schema
			RDF.IFCEngine.SetSPFFHeaderItem(model, 9, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetSchemaName(model));		//	'IFC4X3_ADD2'

			return model;
		}

		public static int_t sdaiCreateModelBN(string schemaName)
		{
			int_t model = RDF.IFCEngine.sdaiCreateModelBN(0, string.Empty, schemaName);

			//	HEADER;
			//	FILE_DESCRIPTION(('ViewDefinition [ReferenceView]'), '2;1');
			//	FILE_NAME('Header example.ifc', '2099-12-31T23:59:59', ('Peter Bonsma'), ('RDF Ltd.'), 'IFC Engine Library, revision 9999, 2099-12-31T23:59:59', 'Company - Application - 1.0.0.0', 'none');
			//	FILE_SCHEMA(('IFC4X3_ADD2'));
			//	ENDSEC;

			//  set Description
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 0, 0, RDF.IFCEngine.sdaiSTRING, "ViewDefinition [ReferenceView]");

			//  set Implementation Level
			RDF.IFCEngine.SetSPFFHeaderItem(model, 1, 0, RDF.IFCEngine.sdaiSTRING, "2;1");

			//  set Name
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 2, 0, RDF.IFCEngine.sdaiSTRING, "Header example.ifc");

			//  set Time Stamp
			RDF.IFCEngine.SetSPFFHeaderItem(model, 3, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetDateTime(model));		//	'2099-12-31T23:59:59'

			//  set Author
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 4, 0, RDF.IFCEngine.sdaiSTRING, "Peter Bonsma");

			//  set Organization
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 5, 0, RDF.IFCEngine.sdaiSTRING, "RDF Ltd.");

			//	set Preprocessor Version
			RDF.IFCEngine.SetSPFFHeaderItem(model, 6, 0, RDF.IFCEngine.sdaiSTRING, GetLibraryIdentifier());					//	'IFC Engine Library, revision 9999, 2099-12-31T23:59:59'

			//  set Originating System
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 7, 0, RDF.IFCEngine.sdaiSTRING, "Company - Application - 1.0.0.0");

			//  set Authorization
			RDF.IFCEngine.SetSPFFHeaderItem(model, 8, 0, RDF.IFCEngine.sdaiSTRING, "none");

			//	set File Schema
			RDF.IFCEngine.SetSPFFHeaderItem(model, 9, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetSchemaName(model));		//	'IFC4X3_ADD2'

			return model;
		}

		public static int_t sdaiCreateModelBN(byte[] schemaName)
		{
			int_t model = RDF.IFCEngine.sdaiCreateModelBN(0, string.Empty, schemaName);

			//	HEADER;
			//	FILE_DESCRIPTION(('ViewDefinition [ReferenceView]'), '2;1');
			//	FILE_NAME('Header example.ifc', '2099-12-31T23:59:59', ('Peter Bonsma'), ('RDF Ltd.'), 'IFC Engine Library, revision 9999, 2099-12-31T23:59:59', 'Company - Application - 1.0.0.0', 'none');
			//	FILE_SCHEMA(('IFC4X3_ADD2'));
			//	ENDSEC;

			//  set Description
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 0, 0, RDF.IFCEngine.sdaiSTRING, "ViewDefinition [ReferenceView]");

			//  set Implementation Level
			RDF.IFCEngine.SetSPFFHeaderItem(model, 1, 0, RDF.IFCEngine.sdaiSTRING, "2;1");

			//  set Name
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 2, 0, RDF.IFCEngine.sdaiSTRING, "Header example.ifc");

			//  set Time Stamp
			RDF.IFCEngine.SetSPFFHeaderItem(model, 3, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetDateTime(model));		//	'2099-12-31T23:59:59'

			//  set Author
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 4, 0, RDF.IFCEngine.sdaiSTRING, "Peter Bonsma");

			//  set Organization
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 5, 0, RDF.IFCEngine.sdaiSTRING, "RDF Ltd.");

			//	set Preprocessor Version
			RDF.IFCEngine.SetSPFFHeaderItem(model, 6, 0, RDF.IFCEngine.sdaiSTRING, GetLibraryIdentifier());					//	'IFC Engine Library, revision 9999, 2099-12-31T23:59:59'

			//  set Originating System
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 7, 0, RDF.IFCEngine.sdaiSTRING, "Company - Application - 1.0.0.0");

			//  set Authorization
			RDF.IFCEngine.SetSPFFHeaderItem(model, 8, 0, RDF.IFCEngine.sdaiSTRING, "none");

			//	set File Schema
			RDF.IFCEngine.SetSPFFHeaderItem(model, 9, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetSchemaName(model));		//	'IFC4X3_ADD2'

			return model;
		}

		/// <summary>
		///		sdaiCreateModelBNUnicode                                (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateModelBNUnicode&lang=CS64)
		///
		///	This function creates and empty model (we expect with a schema file given).
		///	Attributes repository and fileName will be ignored, they are their because of backward compatibility.
		///	A handle to the model will be returned, or 0 in case something went wrong.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateModelBNUnicode")]
		public static extern int_t sdaiCreateModelBNUnicode(int_t repository, string fileName, string schemaName);

		[DllImport(libifcengine, EntryPoint = "sdaiCreateModelBNUnicode")]
		public static extern int_t sdaiCreateModelBNUnicode(int_t repository, string fileName, byte[] schemaName);

		[DllImport(libifcengine, EntryPoint = "sdaiCreateModelBNUnicode")]
		public static extern int_t sdaiCreateModelBNUnicode(int_t repository, byte[] fileName, string schemaName);

		[DllImport(libifcengine, EntryPoint = "sdaiCreateModelBNUnicode")]
		public static extern int_t sdaiCreateModelBNUnicode(int_t repository, byte[] fileName, byte[] schemaName);

		public static int_t sdaiCreateModelBNUnicode(int_t repository, string schemaName)
		{
			int_t model = RDF.IFCEngine.sdaiCreateModelBNUnicode(repository, string.Empty, schemaName);

			//	HEADER;
			//	FILE_DESCRIPTION(('ViewDefinition [ReferenceView]'), '2;1');
			//	FILE_NAME('Header example.ifc', '2099-12-31T23:59:59', ('Peter Bonsma'), ('RDF Ltd.'), 'IFC Engine Library, revision 9999, 2099-12-31T23:59:59', 'Company - Application - 1.0.0.0', 'none');
			//	FILE_SCHEMA(('IFC4X3_ADD2'));
			//	ENDSEC;

			//  set Description
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 0, 0, RDF.IFCEngine.sdaiSTRING, "ViewDefinition [ReferenceView]");

			//  set Implementation Level
			RDF.IFCEngine.SetSPFFHeaderItem(model, 1, 0, RDF.IFCEngine.sdaiSTRING, "2;1");

			//  set Name
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 2, 0, RDF.IFCEngine.sdaiSTRING, "Header example.ifc");

			//  set Time Stamp
			RDF.IFCEngine.SetSPFFHeaderItem(model, 3, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetDateTime(model));		//	'2099-12-31T23:59:59'

			//  set Author
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 4, 0, RDF.IFCEngine.sdaiSTRING, "Peter Bonsma");

			//  set Organization
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 5, 0, RDF.IFCEngine.sdaiSTRING, "RDF Ltd.");

			//	set Preprocessor Version
			RDF.IFCEngine.SetSPFFHeaderItem(model, 6, 0, RDF.IFCEngine.sdaiSTRING, GetLibraryIdentifier());					//	'IFC Engine Library, revision 9999, 2099-12-31T23:59:59'

			//  set Originating System
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 7, 0, RDF.IFCEngine.sdaiSTRING, "Company - Application - 1.0.0.0");

			//  set Authorization
			RDF.IFCEngine.SetSPFFHeaderItem(model, 8, 0, RDF.IFCEngine.sdaiSTRING, "none");

			//	set File Schema
			RDF.IFCEngine.SetSPFFHeaderItem(model, 9, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetSchemaName(model));		//	'IFC4X3_ADD2'

			return model;
		}

		public static int_t sdaiCreateModelBNUnicode(int_t repository, byte[] schemaName)
		{
			int_t model = RDF.IFCEngine.sdaiCreateModelBNUnicode(repository, string.Empty, schemaName);

			//	HEADER;
			//	FILE_DESCRIPTION(('ViewDefinition [ReferenceView]'), '2;1');
			//	FILE_NAME('Header example.ifc', '2099-12-31T23:59:59', ('Peter Bonsma'), ('RDF Ltd.'), 'IFC Engine Library, revision 9999, 2099-12-31T23:59:59', 'Company - Application - 1.0.0.0', 'none');
			//	FILE_SCHEMA(('IFC4X3_ADD2'));
			//	ENDSEC;

			//  set Description
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 0, 0, RDF.IFCEngine.sdaiSTRING, "ViewDefinition [ReferenceView]");

			//  set Implementation Level
			RDF.IFCEngine.SetSPFFHeaderItem(model, 1, 0, RDF.IFCEngine.sdaiSTRING, "2;1");

			//  set Name
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 2, 0, RDF.IFCEngine.sdaiSTRING, "Header example.ifc");

			//  set Time Stamp
			RDF.IFCEngine.SetSPFFHeaderItem(model, 3, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetDateTime(model));		//	'2099-12-31T23:59:59'

			//  set Author
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 4, 0, RDF.IFCEngine.sdaiSTRING, "Peter Bonsma");

			//  set Organization
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 5, 0, RDF.IFCEngine.sdaiSTRING, "RDF Ltd.");

			//	set Preprocessor Version
			RDF.IFCEngine.SetSPFFHeaderItem(model, 6, 0, RDF.IFCEngine.sdaiSTRING, GetLibraryIdentifier());					//	'IFC Engine Library, revision 9999, 2099-12-31T23:59:59'

			//  set Originating System
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 7, 0, RDF.IFCEngine.sdaiSTRING, "Company - Application - 1.0.0.0");

			//  set Authorization
			RDF.IFCEngine.SetSPFFHeaderItem(model, 8, 0, RDF.IFCEngine.sdaiSTRING, "none");

			//	set File Schema
			RDF.IFCEngine.SetSPFFHeaderItem(model, 9, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetSchemaName(model));		//	'IFC4X3_ADD2'

			return model;
		}

		public static int_t sdaiCreateModelBNUnicode(string schemaName)
		{
			int_t model = RDF.IFCEngine.sdaiCreateModelBNUnicode(0, string.Empty, schemaName);

			//	HEADER;
			//	FILE_DESCRIPTION(('ViewDefinition [ReferenceView]'), '2;1');
			//	FILE_NAME('Header example.ifc', '2099-12-31T23:59:59', ('Peter Bonsma'), ('RDF Ltd.'), 'IFC Engine Library, revision 9999, 2099-12-31T23:59:59', 'Company - Application - 1.0.0.0', 'none');
			//	FILE_SCHEMA(('IFC4X3_ADD2'));
			//	ENDSEC;

			//  set Description
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 0, 0, RDF.IFCEngine.sdaiSTRING, "ViewDefinition [ReferenceView]");

			//  set Implementation Level
			RDF.IFCEngine.SetSPFFHeaderItem(model, 1, 0, RDF.IFCEngine.sdaiSTRING, "2;1");

			//  set Name
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 2, 0, RDF.IFCEngine.sdaiSTRING, "Header example.ifc");

			//  set Time Stamp
			RDF.IFCEngine.SetSPFFHeaderItem(model, 3, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetDateTime(model));		//	'2099-12-31T23:59:59'

			//  set Author
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 4, 0, RDF.IFCEngine.sdaiSTRING, "Peter Bonsma");

			//  set Organization
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 5, 0, RDF.IFCEngine.sdaiSTRING, "RDF Ltd.");

			//	set Preprocessor Version
			RDF.IFCEngine.SetSPFFHeaderItem(model, 6, 0, RDF.IFCEngine.sdaiSTRING, GetLibraryIdentifier());					//	'IFC Engine Library, revision 9999, 2099-12-31T23:59:59'

			//  set Originating System
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 7, 0, RDF.IFCEngine.sdaiSTRING, "Company - Application - 1.0.0.0");

			//  set Authorization
			RDF.IFCEngine.SetSPFFHeaderItem(model, 8, 0, RDF.IFCEngine.sdaiSTRING, "none");

			//	set File Schema
			RDF.IFCEngine.SetSPFFHeaderItem(model, 9, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetSchemaName(model));		//	'IFC4X3_ADD2'

			return model;
		}

		public static int_t sdaiCreateModelBNUnicode(byte[] schemaName)
		{
			int_t model = RDF.IFCEngine.sdaiCreateModelBNUnicode(0, string.Empty, schemaName);

			//	HEADER;
			//	FILE_DESCRIPTION(('ViewDefinition [ReferenceView]'), '2;1');
			//	FILE_NAME('Header example.ifc', '2099-12-31T23:59:59', ('Peter Bonsma'), ('RDF Ltd.'), 'IFC Engine Library, revision 9999, 2099-12-31T23:59:59', 'Company - Application - 1.0.0.0', 'none');
			//	FILE_SCHEMA(('IFC4X3_ADD2'));
			//	ENDSEC;

			//  set Description
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 0, 0, RDF.IFCEngine.sdaiSTRING, "ViewDefinition [ReferenceView]");

			//  set Implementation Level
			RDF.IFCEngine.SetSPFFHeaderItem(model, 1, 0, RDF.IFCEngine.sdaiSTRING, "2;1");

			//  set Name
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 2, 0, RDF.IFCEngine.sdaiSTRING, "Header example.ifc");

			//  set Time Stamp
			RDF.IFCEngine.SetSPFFHeaderItem(model, 3, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetDateTime(model));		//	'2099-12-31T23:59:59'

			//  set Author
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 4, 0, RDF.IFCEngine.sdaiSTRING, "Peter Bonsma");

			//  set Organization
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 5, 0, RDF.IFCEngine.sdaiSTRING, "RDF Ltd.");

			//	set Preprocessor Version
			RDF.IFCEngine.SetSPFFHeaderItem(model, 6, 0, RDF.IFCEngine.sdaiSTRING, GetLibraryIdentifier());					//	'IFC Engine Library, revision 9999, 2099-12-31T23:59:59'

			//  set Originating System
			//RDF.IFCEngine.SetSPFFHeaderItem(model, 7, 0, RDF.IFCEngine.sdaiSTRING, "Company - Application - 1.0.0.0");

			//  set Authorization
			RDF.IFCEngine.SetSPFFHeaderItem(model, 8, 0, RDF.IFCEngine.sdaiSTRING, "none");

			//	set File Schema
			RDF.IFCEngine.SetSPFFHeaderItem(model, 9, 0, RDF.IFCEngine.sdaiSTRING, RDF.IFCEngine.GetSchemaName(model));		//	'IFC4X3_ADD2'

			return model;
		}

		/// <summary>
		///		sdaiOpenModelBN                                         (https://rdf.bg/ifcdoc/index.html?topic=sdaiOpenModelBN&lang=CS64)
		///
		///	This function opens the model on location fileName.
		///	Attribute repository will be ignored, they are their because of backward compatibility.
		///	A handle to the model will be returned, or 0 in case something went wrong.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiOpenModelBN")]
		public static extern int_t sdaiOpenModelBN(int_t repository, string fileName, string schemaName);

		[DllImport(libifcengine, EntryPoint = "sdaiOpenModelBN")]
		public static extern int_t sdaiOpenModelBN(int_t repository, string fileName, byte[] schemaName);

		[DllImport(libifcengine, EntryPoint = "sdaiOpenModelBN")]
		public static extern int_t sdaiOpenModelBN(int_t repository, byte[] fileName, string schemaName);

		[DllImport(libifcengine, EntryPoint = "sdaiOpenModelBN")]
		public static extern int_t sdaiOpenModelBN(int_t repository, byte[] fileName, byte[] schemaName);

		/// <summary>
		///		sdaiOpenModelBNUnicode                                  (https://rdf.bg/ifcdoc/index.html?topic=sdaiOpenModelBNUnicode&lang=CS64)
		///
		///	This function opens the model on location fileName.
		///	Attribute repository will be ignored, they are their because of backward compatibility.
		///	A handle to the model will be returned, or 0 in case something went wrong.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiOpenModelBNUnicode")]
		public static extern int_t sdaiOpenModelBNUnicode(int_t repository, string fileName, string schemaName);

		[DllImport(libifcengine, EntryPoint = "sdaiOpenModelBNUnicode")]
		public static extern int_t sdaiOpenModelBNUnicode(int_t repository, string fileName, byte[] schemaName);

		[DllImport(libifcengine, EntryPoint = "sdaiOpenModelBNUnicode")]
		public static extern int_t sdaiOpenModelBNUnicode(int_t repository, byte[] fileName, string schemaName);

		[DllImport(libifcengine, EntryPoint = "sdaiOpenModelBNUnicode")]
		public static extern int_t sdaiOpenModelBNUnicode(int_t repository, byte[] fileName, byte[] schemaName);

		/// <summary>
		///		engiOpenModelByStream                                   (https://rdf.bg/ifcdoc/index.html?topic=engiOpenModelByStream&lang=CS64)
		///
		///	This function opens the model via a stream.
		///	Attribute repository will be ignored, they are their because of backward compatibility.
		///	A handle to the model will be returned, or 0 in case something went wrong.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiOpenModelByStream")]
		public static extern int_t engiOpenModelByStream(int_t repository, [MarshalAs(UnmanagedType.FunctionPtr)] ReadCallBackFunction callback, string schemaName);

		[DllImport(libifcengine, EntryPoint = "engiOpenModelByStream")]
		public static extern int_t engiOpenModelByStream(int_t repository, [MarshalAs(UnmanagedType.FunctionPtr)] ReadCallBackFunction callback, byte[] schemaName);

		/// <summary>
		///		engiOpenModelByArray                                    (https://rdf.bg/ifcdoc/index.html?topic=engiOpenModelByArray&lang=CS64)
		///
		///	This function opens the model via an array.
		///	Attribute repository will be ignored, they are their because of backward compatibility.
		///	A handle to the model will be returned, or 0 in case something went wrong.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiOpenModelByArray")]
		public static extern int_t engiOpenModelByArray(int_t repository, byte[] content, int_t size, string schemaName);

		[DllImport(libifcengine, EntryPoint = "engiOpenModelByArray")]
		public static extern int_t engiOpenModelByArray(int_t repository, byte[] content, int_t size, byte[] schemaName);

		/// <summary>
		///		sdaiSaveModelBN                                         (https://rdf.bg/ifcdoc/index.html?topic=sdaiSaveModelBN&lang=CS64)
		///
		///	This function saves the model (char file name).
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as a model handle
		///		2 - file at path location cannot be created/overwritten
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelBN")]
		public static extern int_t sdaiSaveModelBN(int_t model, string fileName);

		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelBN")]
		public static extern int_t sdaiSaveModelBN(int_t model, byte[] fileName);

		/// <summary>
		///		sdaiSaveModelBNUnicode                                  (https://rdf.bg/ifcdoc/index.html?topic=sdaiSaveModelBNUnicode&lang=CS64)
		///
		///	This function saves the model (wchar, i.e. Unicode file name).
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as a model handle
		///		2 - file at path location cannot be created/overwritten
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelBNUnicode")]
		public static extern int_t sdaiSaveModelBNUnicode(int_t model, string fileName);

		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelBNUnicode")]
		public static extern int_t sdaiSaveModelBNUnicode(int_t model, byte[] fileName);

		/// <summary>
		///		engiSaveModelByStream                                   (https://rdf.bg/ifcdoc/index.html?topic=engiSaveModelByStream&lang=CS64)
		///
		///	This function saves the model as a stream.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as a model handle
		///		2 - callback function not recognized
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiSaveModelByStream")]
		public static extern int_t engiSaveModelByStream(int_t model, [MarshalAs(UnmanagedType.FunctionPtr)] WriteCallBackFunction callback, int_t size);

		/// <summary>
		///		engiSaveModelByArray                                    (https://rdf.bg/ifcdoc/index.html?topic=engiSaveModelByArray&lang=CS64)
		///
		///	This function saves the model as an array.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as a model handle
		///		2 - content or size could not be set
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiSaveModelByArray")]
		public static extern int_t engiSaveModelByArray(int_t model, byte[] content, out int_t size);

		/// <summary>
		///		sdaiSaveModelAsXmlBN                                    (https://rdf.bg/ifcdoc/index.html?topic=sdaiSaveModelAsXmlBN&lang=CS64)
		///
		///	This function saves the model as XML according to IFC2x3's way of XML serialization (char file name).
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as a model handle
		///		2 - file at path location cannot be created/overwritten
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelAsXmlBN")]
		public static extern int_t sdaiSaveModelAsXmlBN(int_t model, string fileName);

		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelAsXmlBN")]
		public static extern int_t sdaiSaveModelAsXmlBN(int_t model, byte[] fileName);

		/// <summary>
		///		sdaiSaveModelAsXmlBNUnicode                             (https://rdf.bg/ifcdoc/index.html?topic=sdaiSaveModelAsXmlBNUnicode&lang=CS64)
		///
		///	This function saves the model as XML according to IFC2x3's way of XML serialization (wchar, i.e. Unicode file name).
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as a model handle
		///		2 - file at path location cannot be created/overwritten
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelAsXmlBNUnicode")]
		public static extern int_t sdaiSaveModelAsXmlBNUnicode(int_t model, string fileName);

		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelAsXmlBNUnicode")]
		public static extern int_t sdaiSaveModelAsXmlBNUnicode(int_t model, byte[] fileName);

		/// <summary>
		///		sdaiSaveModelAsSimpleXmlBN                              (https://rdf.bg/ifcdoc/index.html?topic=sdaiSaveModelAsSimpleXmlBN&lang=CS64)
		///
		///	This function saves the model as XML according to IFC4's way of XML serialization (char file name).
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as a model handle
		///		2 - file at path location cannot be created/overwritten
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelAsSimpleXmlBN")]
		public static extern int_t sdaiSaveModelAsSimpleXmlBN(int_t model, string fileName);

		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelAsSimpleXmlBN")]
		public static extern int_t sdaiSaveModelAsSimpleXmlBN(int_t model, byte[] fileName);

		/// <summary>
		///		sdaiSaveModelAsSimpleXmlBNUnicode                       (https://rdf.bg/ifcdoc/index.html?topic=sdaiSaveModelAsSimpleXmlBNUnicode&lang=CS64)
		///
		///	This function saves the model as XML according to IFC4's way of XML serialization (wchar, i.e. Unicode file name).
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as a model handle
		///		2 - file at path location cannot be created/overwritten
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelAsSimpleXmlBNUnicode")]
		public static extern int_t sdaiSaveModelAsSimpleXmlBNUnicode(int_t model, string fileName);

		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelAsSimpleXmlBNUnicode")]
		public static extern int_t sdaiSaveModelAsSimpleXmlBNUnicode(int_t model, byte[] fileName);

		/// <summary>
		///		sdaiSaveModelAsJsonBN                                   (https://rdf.bg/ifcdoc/index.html?topic=sdaiSaveModelAsJsonBN&lang=CS64)
		///
		///	This function saves the model as JSON according to IFC4's way of JSON serialization (char file name).
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as a model handle
		///		2 - file at path location cannot be created/overwritten
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelAsJsonBN")]
		public static extern int_t sdaiSaveModelAsJsonBN(int_t model, string fileName);

		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelAsJsonBN")]
		public static extern int_t sdaiSaveModelAsJsonBN(int_t model, byte[] fileName);

		/// <summary>
		///		sdaiSaveModelAsJsonBNUnicode                            (https://rdf.bg/ifcdoc/index.html?topic=sdaiSaveModelAsJsonBNUnicode&lang=CS64)
		///
		///	This function saves the model as JSON according to IFC4's way of JSON serialization (wchar, i.e. Unicode file name).
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as a model handle
		///		2 - file at path location cannot be created/overwritten
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelAsJsonBNUnicode")]
		public static extern int_t sdaiSaveModelAsJsonBNUnicode(int_t model, string fileName);

		[DllImport(libifcengine, EntryPoint = "sdaiSaveModelAsJsonBNUnicode")]
		public static extern int_t sdaiSaveModelAsJsonBNUnicode(int_t model, byte[] fileName);

		/// <summary>
		///		engiSaveSchemaBN                                        (https://rdf.bg/ifcdoc/index.html?topic=engiSaveSchemaBN&lang=CS64)
		///
		///	This function saves the schema.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as a model handle
		///		2 - file at path location cannot be created/overwritten
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiSaveSchemaBN")]
		public static extern int_t engiSaveSchemaBN(int_t model, string filePath);

		[DllImport(libifcengine, EntryPoint = "engiSaveSchemaBN")]
		public static extern int_t engiSaveSchemaBN(int_t model, byte[] filePath);

		/// <summary>
		///		engiSaveSchemaBNUnicode                                 (https://rdf.bg/ifcdoc/index.html?topic=engiSaveSchemaBNUnicode&lang=CS64)
		///
		///	This function saves the schema (wchar, i.e. Unicode file name).
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as a model handle
		///		2 - file at path location cannot be created/overwritten
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiSaveSchemaBNUnicode")]
		public static extern int_t engiSaveSchemaBNUnicode(int_t model, string filePath);

		[DllImport(libifcengine, EntryPoint = "engiSaveSchemaBNUnicode")]
		public static extern int_t engiSaveSchemaBNUnicode(int_t model, byte[] filePath);

		/// <summary>
		///		sdaiCloseModel                                          (https://rdf.bg/ifcdoc/index.html?topic=sdaiCloseModel&lang=CS64)
		///
		///	This function closes the model. After this call no instance handles will be available including all
		///	handles referencing the geometry of this specific file, in default compilation the model itself will
		///	be known in the kernel, however known to be disabled. Calls containing the model reference will be
		///	protected from crashing when called.
		///
		///	If the model is closed successfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as a model handle
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCloseModel")]
		public static extern int_t sdaiCloseModel(int_t model);

		/// <summary>
		///		setPrecisionDoubleExport                                (https://rdf.bg/ifcdoc/index.html?topic=setPrecisionDoubleExport&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "setPrecisionDoubleExport")]
		public static extern void setPrecisionDoubleExport(int_t model, int_t precisionCap, int_t precisionRound, [param: MarshalAs(UnmanagedType.U1)] bool clean);

		//
		//  Schema Reading API Calls
		//

		/// <summary>
		///		engiGetNextTypeDeclarationIterator                      (https://rdf.bg/ifcdoc/index.html?topic=engiGetNextTypeDeclarationIterator&lang=CS64)
		///
		///	This call returns next iterator of EXPRESS schema declarations for entities and types.
		///	If the input iterator is NULL it returns first iterator.
		///	If the input iterator is last it returns NULL.
		///	The declaration can be ENTITY, TYPE ENUM, TYPE SELECT, or defined TYPE.
		///	Use engiGetDeclarationFromIterator to access the further information.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetNextTypeDeclarationIterator")]
		public static extern int_t engiGetNextTypeDeclarationIterator(int_t model, int_t iterator);

		/// <summary>
		///		engiGetTypeDeclarationFromIterator                      (https://rdf.bg/ifcdoc/index.html?topic=engiGetTypeDeclarationFromIterator&lang=CS64)
		///
		///	This call returns handle to the EXPRESS schema declaration from iterator.
		///	The declaration can be ENTITY, TYPE ENUM, TYPE SELECT, or defined TYPE.
		///	Use engiGetDeclarationType to access the further information.
		///	Use engiGetNextTypeDeclarationIterator to iterate declarations.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetTypeDeclarationFromIterator")]
		public static extern int_t engiGetTypeDeclarationFromIterator(int_t model, int_t iterator);

		/// <summary>
		///		engiGetSchemaScriptDeclarationByIterator                (https://rdf.bg/ifcdoc/index.html?topic=engiGetSchemaScriptDeclarationByIterator&lang=CS64)
		///
		///	This call iterates EXPRESS schema declarations of FUNCTION, PROCEDURE or RULE.
		///	If prev is NULL it returns first declaration of above kinds.
		///	If prev is the last declaration it returns NULL.
		///	Use engiGetDeclarationType to access the further information.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetSchemaScriptDeclarationByIterator")]
		public static extern int_t engiGetSchemaScriptDeclarationByIterator(int_t model, int_t prev);

		/// <summary>
		///		engiGetDeclarationType                                  (https://rdf.bg/ifcdoc/index.html?topic=engiGetDeclarationType&lang=CS64)
		///
		///	This call returns a type of the EXPRESS schema declarations from its handle.
		///
		///	The following functions can be used to get further information
		///		ENTITY: this SchemaDecl can be casted to SdaiEntity and used in engiGetEntityName and any other entity inquiry function
		///		TYPE ENUM: engiGetEnumerationElement
		///		TYPE SELECT: engiGetSelectElement
		///		DEFINED_TYPE: engiGetDefinedType
		///		FUNCTION, PROCEDURE, RULE, WHERE_RULE: engiGetScriptText
		///
		///	Use engiGetTypeDeclarationFromIterator or engiGetSchemaScriptDeclarationByIterator to obtain declaration handle.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetDeclarationType")]
		public static extern enum_express_declaration engiGetDeclarationType(int_t declaration);

		/// <summary>
		///		engiGetEnumerationElement                               (https://rdf.bg/ifcdoc/index.html?topic=engiGetEnumerationElement&lang=CS64)
		///
		///	This call returns a name of the enumeration element with the given index (zero based).
		///	It returns NULL if the index out of range.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEnumerationElement")]
		public static extern IntPtr engiGetEnumerationElement(int_t enumeration, int_t index);

		/// <summary>
		///		engiGetSelectElement                                    (https://rdf.bg/ifcdoc/index.html?topic=engiGetSelectElement&lang=CS64)
		///
		///	This call returns a declaration handle of the select element with the given index (zero based).
		///	It returns 0 if the index out of range.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetSelectElement")]
		public static extern int_t engiGetSelectElement(int_t select, int_t index);

		/// <summary>
		///		engiGetDefinedType                                      (https://rdf.bg/ifcdoc/index.html?topic=engiGetDefinedType&lang=CS64)
		///
		///	This call returns a simple type for defined type handle and can inquire referenced type, if any.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetDefinedType")]
		public static extern enum_express_data_type engiGetDefinedType(int_t definedType, out int_t referencedDeclaration, out int_t aggregationDefinition);

		/// <summary>
		///		engiGetScriptText                                       (https://rdf.bg/ifcdoc/index.html?topic=engiGetScriptText&lang=CS64)
		///
		///	This call returns name and body text for entity local (where) rule, schema rule, function or procedure.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetScriptText")]
		public static extern void engiGetScriptText(int_t declaration, out IntPtr label, out IntPtr text);

		public static void engiGetScriptText(int_t declaration, out string label, out string text)
		{
			IntPtr labelIntPtr = IntPtr.Zero;
			IntPtr textIntPtr = IntPtr.Zero;

			engiGetScriptText(declaration, out labelIntPtr, out textIntPtr);

			label = marshalPtrToString(sdaiEXPRESSSTRING, labelIntPtr) ?? string.Empty;
			text = marshalPtrToString(sdaiEXPRESSSTRING, textIntPtr) ?? string.Empty;
		}

		/// <summary>
		///		engiEvaluateScriptExpression                            (https://rdf.bg/ifcdoc/index.html?topic=engiEvaluateScriptExpression&lang=CS64)
		///
		///	This function can evaluate EXPRESS expression for entity where rule or derived attribute,
		///	valueType, value and return type work similary to sdaiGetAttr.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiEvaluateScriptExpression")]
		public static extern int_t engiEvaluateScriptExpression(int_t model, int_t instance, int_t expression, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] out bool value);

		[DllImport(libifcengine, EntryPoint = "engiEvaluateScriptExpression")]
		public static extern int_t engiEvaluateScriptExpression(int_t model, int_t instance, int_t expression, int_t valueType, out int_t value);

		[DllImport(libifcengine, EntryPoint = "engiEvaluateScriptExpression")]
		public static extern int_t engiEvaluateScriptExpression(int_t model, int_t instance, int_t expression, int_t valueType, out double value);

		[DllImport(libifcengine, EntryPoint = "engiEvaluateScriptExpression")]
		public static extern int_t engiEvaluateScriptExpression(int_t model, int_t instance, int_t expression, int_t valueType, out IntPtr value);

		public static int_t engiEvaluateScriptExpression(int_t model, int_t instance, int_t expression, int_t valueType, out string value)
		{
			value = string.Empty;
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				IntPtr ptr = IntPtr.Zero;
				var ret = engiEvaluateScriptExpression(model, instance, expression, valueType, out ptr);
				if (ret != 0 && ptr != IntPtr.Zero)
				{
					value = marshalPtrToString(valueType, ptr) ?? string.Empty;
					return ret;
				}
			}
			return 0;
		}

		/// <summary>
		///		sdaiGetEntity                                           (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetEntity&lang=CS64)
		///
		///	This call retrieves a handle to an entity based on a given entity name.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetEntity")]
		public static extern int_t sdaiGetEntity(int_t model, string entityName);

		[DllImport(libifcengine, EntryPoint = "sdaiGetEntity")]
		public static extern int_t sdaiGetEntity(int_t model, byte[] entityName);

		/// <summary>
		///		sdaiGetComplexEntity                                    (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetComplexEntity&lang=CS64)
		///
		///	This call retrieves a handle to an entity composed of the supplied simple entity types.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetComplexEntity")]
		public static extern int_t sdaiGetComplexEntity(int_t model, int_t entityList);

		/// <summary>
		///		sdaiGetComplexEntityBN                                  (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetComplexEntityBN&lang=CS64)
		///
		///	This call retrieves a handle to an entity composed of the supplied simple entity types.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetComplexEntityBN")]
		public static extern int_t sdaiGetComplexEntityBN(int_t model, int_t nameNumber, out IntPtr nameVector);

		/// <summary>
		///		engiGetEntityModel                                      (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityModel&lang=CS64)
		///
		///	This call retrieves a model based on a given entity handle.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityModel")]
		public static extern int_t engiGetEntityModel(int_t entity);

		/// <summary>
		///		engiGetEntityAttributePosition                          (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityAttributePosition&lang=CS64)
		///
		///	Get a position in a step file record where the value of the attribute is stored for simple instance or for component of complex instance.
		///	In case of complex entities 'entity' is a component of the complex entity.
		///	The position is 0-based.
		///	Returns -1 if the attribute has no slot to store value (inverse, pure derived or irrelevant attribute) or when 'entity' is a complex entity.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityAttributePosition")]
		public static extern int_t engiGetEntityAttributePosition(int_t entity, int_t attribute, [param: MarshalAs(UnmanagedType.U1)] bool forSimpleInstance);

		/// <summary>
		///		engiGetEntityCount                                      (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityCount&lang=CS64)
		///
		///	Returns the total number of entities within the loaded schema.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityCount")]
		public static extern int_t engiGetEntityCount(int_t model);

		/// <summary>
		///		engiGetEntityElement                                    (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityElement&lang=CS64)
		///
		///	This call returns a specific entity based on an index, the index needs to be 0 or higher but lower then the number of entities in the loaded schema.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityElement")]
		public static extern int_t engiGetEntityElement(int_t model, int_t index);

		/// <summary>
		///		sdaiGetEntityExtent                                     (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetEntityExtent&lang=CS64)
		///
		///	This call retrieves an aggregation that contains all instances of the entity given.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetEntityExtent")]
		public static extern int_t sdaiGetEntityExtent(int_t model, int_t entity);

		/// <summary>
		///		sdaiGetEntityExtentBN                                   (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetEntityExtentBN&lang=CS64)
		///
		///	This call retrieves an aggregation that contains all instances of the entity given.
		///
		///	Technically sdaiGetEntityExtentBN will transform into the following call
		///		sdaiGetEntityExtent(
		///				model,
		///				sdaiGetEntity(
		///						model,
		///						entityName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetEntityExtentBN")]
		public static extern int_t sdaiGetEntityExtentBN(int_t model, string entityName);

		[DllImport(libifcengine, EntryPoint = "sdaiGetEntityExtentBN")]
		public static extern int_t sdaiGetEntityExtentBN(int_t model, byte[] entityName);

		/// <summary>
		///		engiGetEntityNameEx                                     (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityNameEx&lang=CS64)
		///
		///	This call can be used to get the name of the given entity.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityNameEx")]
		public static extern IntPtr engiGetEntityNameEx(int_t entity, int_t valueType, out IntPtr entityName, [param: MarshalAs(UnmanagedType.U1)] bool displayName);

		/// <summary>
		///		engiGetEntityName                                       (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityName&lang=CS64)
		///
		///	This call can be used to get the name of the given entity.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityName")]
		public static extern IntPtr engiGetEntityName(int_t entity, int_t valueType, out IntPtr entityName);

		public static string engiGetEntityName(int_t entity)
		{
			IntPtr entityName = IntPtr.Zero;
			engiGetEntityName(entity, sdaiSTRING, out entityName);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(entityName) ?? string.Empty;
		}

		/// <summary>
		///		engiGetEntityNoAttributes                               (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityNoAttributes&lang=CS64)
		///
		///	This call returns the number of arguments, this includes the arguments of its (nested) parents and inverse arguments.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityNoAttributes")]
		public static extern int_t engiGetEntityNoAttributes(int_t entity);

		/// <summary>
		///		engiGetEntityNoAttributesEx                             (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityNoAttributesEx&lang=CS64)
		///
		///	This call returns the number of attributes, inclusion of parents and inverse depends on includeParent and includeInverse values.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityNoAttributesEx")]
		public static extern int_t engiGetEntityNoAttributesEx(int_t entity, [param: MarshalAs(UnmanagedType.U1)] bool includeParent, [param: MarshalAs(UnmanagedType.U1)] bool includeInverse);

		/// <summary>
		///		engiGetEntityParent                                     (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityParent&lang=CS64)
		///
		///	Returns the first parent entity, for example the parent of IfcObject is IfcObjectDefinition, of IfcObjectDefinition is IfcRoot and of IfcRoot is 0.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityParent")]
		public static extern int_t engiGetEntityParent(int_t entity);

		/// <summary>
		///		engiGetEntityNoParents                                  (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityNoParents&lang=CS64)
		///
		///	Returns number of parent entities.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityNoParents")]
		public static extern int_t engiGetEntityNoParents(int_t entity);

		/// <summary>
		///		engiGetEntityParentEx                                   (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityParentEx&lang=CS64)
		///
		///	Returns the N-th parent of entity or NULL if index exceeds number of parents.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityParentEx")]
		public static extern int_t engiGetEntityParentEx(int_t entity, int_t index);

		/// <summary>
		///		engiIsParentOf                                          (https://rdf.bg/ifcdoc/index.html?topic=engiIsParentOf&lang=CS64)
		///
		///	Checks if the entity is a supertype of another entity.
		///	An entity is supertype of itself.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiIsParentOf")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiIsParentOf(int_t superType, int_t subType);

		/// <summary>
		///		engiGetAttrDerived                                      (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrDerived&lang=CS64)
		///
		///	This function checks if the attribute is derived and returns a script to be used to calculate the value of the attribute.
		///	If entity is NULL it checks declaration in defining entity (the most common supertype where the attribute is first declared), 
		///	otherwise it also checks the actual redeclaration for specified entity. 
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrDerived")]
		public static extern int_t engiGetAttrDerived(int_t entity, int_t attribute);

		/// <summary>
		///		engiGetAttrDerivedBN                                    (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrDerivedBN&lang=CS64)
		///
		///	This call can be used to check if an attribute is defined schema wise in the context of a certain entity.
		///
		///	Technically engiGetAttrDerivedBN will transform into the following call
		///		engiGetAttrDerived(
		///				entity,
		///				sdaiGetAttrDefinition(
		///						entity,
		///						attributeName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrDerivedBN")]
		public static extern int_t engiGetAttrDerivedBN(int_t entity, string attributeName);

		[DllImport(libifcengine, EntryPoint = "engiGetAttrDerivedBN")]
		public static extern int_t engiGetAttrDerivedBN(int_t entity, byte[] attributeName);

		/// <summary>
		///		engiIsAttrInverse                                       (https://rdf.bg/ifcdoc/index.html?topic=engiIsAttrInverse&lang=CS64)
		///
		///	This call can be used to check if an attribute is an inverse relation
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiIsAttrInverse")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiIsAttrInverse(int_t attribute);

		/// <summary>
		///		engiIsAttrInverseBN                                     (https://rdf.bg/ifcdoc/index.html?topic=engiIsAttrInverseBN&lang=CS64)
		///
		///	This call can be used to check if an attribute is an inverse relation.
		///
		///	Technically engiIsAttrInverseBN will transform into the following call
		///		engiIsAttrInverse(
		///				sdaiGetAttrDefinition(
		///						entity,
		///						attributeName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiIsAttrInverseBN")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiIsAttrInverseBN(int_t entity, string attributeName);

		[DllImport(libifcengine, EntryPoint = "engiIsAttrInverseBN")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiIsAttrInverseBN(int_t entity, byte[] attributeName);

		/// <summary>
		///		engiIsAttrOptional                                      (https://rdf.bg/ifcdoc/index.html?topic=engiIsAttrOptional&lang=CS64)
		///
		///	This call can be used to check if an attribute is optional.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiIsAttrOptional")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiIsAttrOptional(int_t attribute);

		/// <summary>
		///		engiIsAttrOptionalBN                                    (https://rdf.bg/ifcdoc/index.html?topic=engiIsAttrOptionalBN&lang=CS64)
		///
		///	This call can be used to check if an attribute is optional.
		///
		///	Technically engiIsAttrOptionalBN will transform into the following call
		///		engiIsAttrOptional(
		///				sdaiGetAttrDefinition(
		///						entity,
		///						attributeName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiIsAttrOptionalBN")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiIsAttrOptionalBN(int_t entity, string attributeName);

		[DllImport(libifcengine, EntryPoint = "engiIsAttrOptionalBN")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiIsAttrOptionalBN(int_t entity, byte[] attributeName);

		/// <summary>
		///		engiGetAttrRedeclarationByIterator                      (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrRedeclarationByIterator&lang=CS64)
		///
		///	Iterates actual attribute redeclarations for given entity.
		///	sdaiGetAttrDefinition and other functions returns the first definition in the most common supertype. This function allow to explore redeclarations by subtypes.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrRedeclarationByIterator")]
		public static extern int_t engiGetAttrRedeclarationByIterator(int_t entity, int_t attribute, int_t prevRedeclaration);

		/// <summary>
		///		engiGetAttrDomainName                                   (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrDomainName&lang=CS64)
		///
		///	This call can be used to get the domain of an attribute.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrDomainName")]
		public static extern IntPtr engiGetAttrDomainName(int_t attribute, out IntPtr domainName);

		public static string engiGetAttrDomainName(int_t attribute)
		{
			IntPtr domainName = IntPtr.Zero;

			if (IntPtr.Zero != engiGetAttrDomainName(attribute, out domainName))
				return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(domainName) ?? string.Empty;
			else
				return string.Empty;
		}

		/// <summary>
		///		engiGetAttrDomainNameBN                                 (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrDomainNameBN&lang=CS64)
		///
		///	This call can be used to get the domain of an attribute.
		///
		///	Technically engiGetAttrDomainNameBN will transform into the following call
		///		engiGetAttrDomainName(
		///				sdaiGetAttrDefinition(
		///						entity,
		///						attributeName
		///					),
		///				domainName
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrDomainNameBN")]
		public static extern IntPtr engiGetAttrDomainNameBN(int_t entity, string attributeName, out IntPtr domainName);

		[DllImport(libifcengine, EntryPoint = "engiGetAttrDomainNameBN")]
		public static extern IntPtr engiGetAttrDomainNameBN(int_t entity, byte[] attributeName, out IntPtr domainName);

		public static string engiGetAttrDomainNameBN(int_t entity, string attributeName)
		{
			IntPtr domainName = IntPtr.Zero;
			engiGetAttrDomainNameBN(entity, attributeName, out domainName);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(domainName) ?? string.Empty;
		}

		public static string engiGetAttrDomainNameBN(int_t entity, byte[] attributeName)
		{
			IntPtr domainName = IntPtr.Zero;
			engiGetAttrDomainNameBN(entity, attributeName, out domainName);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(domainName) ?? string.Empty;
		}

		/// <summary>
		///		engiIsEntityAbstract                                    (https://rdf.bg/ifcdoc/index.html?topic=engiIsEntityAbstract&lang=CS64)
		///
		///	This call can be used to check if an entity is abstract.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiIsEntityAbstract")]
		public static extern int_t engiIsEntityAbstract(int_t entity);

		/// <summary>
		///		engiIsEntityAbstractBN                                  (https://rdf.bg/ifcdoc/index.html?topic=engiIsEntityAbstractBN&lang=CS64)
		///
		///	This call can be used to check if an entity is abstract.
		///
		///	Technically engiIsEntityAbstractBN will transform into the following call
		///		engiIsEntityAbstract(
		///				sdaiGetEntity(
		///						model,
		///						entityName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiIsEntityAbstractBN")]
		public static extern int_t engiIsEntityAbstractBN(int_t model, string entityName);

		[DllImport(libifcengine, EntryPoint = "engiIsEntityAbstractBN")]
		public static extern int_t engiIsEntityAbstractBN(int_t model, byte[] entityName);

		/// <summary>
		///		engiGetEnumerationValue                                 (https://rdf.bg/ifcdoc/index.html?topic=engiGetEnumerationValue&lang=CS64)
		///
		///	Allows to retrieve enumeration values of an attribute by index.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEnumerationValue")]
		public static extern IntPtr engiGetEnumerationValue(int_t attribute, int_t index, int_t valueType, out IntPtr enumerationValue);

		public static string engiGetEnumerationValue(int_t attribute, int_t index)
		{
			IntPtr enumerationValue = IntPtr.Zero;
			engiGetEnumerationValue(attribute, index, sdaiSTRING, out enumerationValue);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(enumerationValue) ?? string.Empty;
		}

		/// <summary>
		///		engiGetEntityAttributeByIterator                        (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityAttributeByIterator&lang=CS64)
		///
		///	Iterates attribute definition of the entity.
		///	Includes explicit, inverse and derived attributes defined by this or parent entities.
		///	If a explicit attribute is also known as derived it's reported ones as explicit.
		///	Returns first attribute if prev is NULL.
		///	Returns NULL when prev is the last attribute.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityAttributeByIterator")]
		public static extern int_t engiGetEntityAttributeByIterator(int_t entity, int_t prev);

		/// <summary>
		///		engiGetAggregationDefinition                            (https://rdf.bg/ifcdoc/index.html?topic=engiGetAggregationDefinition&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAggregationDefinition")]
		public static extern void engiGetAggregationDefinition(int_t aggregationDefinition, out enum_express_aggr aggregationType, out int_t cardinalityMin, out int_t cardinalityMax, [param: MarshalAs(UnmanagedType.U1)] out bool optional, [param: MarshalAs(UnmanagedType.U1)] out bool unique, out int_t nextAggregationLevel);

		/// <summary>
		///		engiGetEntityUniqueRuleByIterator                       (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityUniqueRuleByIterator&lang=CS64)
		///
		///	Iterates unique rules of the entity.
		///	Includes this but not parent entities.
		///	Returns first rule if prev is NULL.
		///	Returns NULL when prev is the last rule.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityUniqueRuleByIterator")]
		public static extern int_t engiGetEntityUniqueRuleByIterator(int_t entity, int_t prev, out IntPtr label);

		public static int_t engiGetEntityUniqueRuleByIterator(int_t entity, int_t prev, out string label)
		{
			label = string.Empty;
			IntPtr ptr = IntPtr.Zero;
			var next = engiGetEntityUniqueRuleByIterator(entity, prev, out ptr);
			if (next != 0)
				label = marshalPtrToString(sdaiEXPRESSSTRING, ptr) ?? string.Empty;
			return next;
		}

		/// <summary>
		///		engiGetEntityUniqueRuleAttributeByIterator              (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityUniqueRuleAttributeByIterator&lang=CS64)
		///
		///	Iterates attributes of unique rule.
		///	Returns first attribute name if prev is NULL.
		///	Returns NULL when prev is the name of the last attribute.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityUniqueRuleAttributeByIterator")]
		public static extern IntPtr engiGetEntityUniqueRuleAttributeByIterator(int_t rule, string prev, out IntPtr domain);

		[DllImport(libifcengine, EntryPoint = "engiGetEntityUniqueRuleAttributeByIterator")]
		public static extern IntPtr engiGetEntityUniqueRuleAttributeByIterator(int_t rule, byte[] prev, out IntPtr domain);

		public static string engiGetEntityUniqueRuleAttributeByIterator(int_t rule, string prev, out string domain)
		{
			domain = string.Empty;
			IntPtr domainIntPtr = IntPtr.Zero;
			IntPtr ret = engiGetEntityUniqueRuleAttributeByIterator(rule, prev, out domainIntPtr);
			if (ret != IntPtr.Zero)
			{
				domain = marshalPtrToString(sdaiEXPRESSSTRING, domainIntPtr) ?? string.Empty;
			}
			return marshalPtrToString(sdaiEXPRESSSTRING, ret) ?? string.Empty;
		}

		/// <summary>
		///		engiGetEntityWhereRuleByIterator                        (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityWhereRuleByIterator&lang=CS64)
		///
		///	Iterates where rules of the entity or defined type.
		///	Declaration can be ENTITY or DEFINED_TYPE.
		///	Includes this but not parent entities or types.
		///	Returns first rule if prev is NULL.
		///	Returns NULL when prev is the last rule.
		///	Use engiGetScriptText to get further information.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityWhereRuleByIterator")]
		public static extern int_t engiGetEntityWhereRuleByIterator(int_t declaration, int_t prev, out IntPtr label);

		public static int_t engiGetEntityWhereRuleByIterator(int_t declaration, int_t prev, out string label)
		{
			label = string.Empty;
			IntPtr ptr = IntPtr.Zero;
			var next = engiGetEntityWhereRuleByIterator(declaration, prev, out ptr);
			if (next != 0)
				label = marshalPtrToString(sdaiEXPRESSSTRING, ptr) ?? string.Empty;
			return next;
		}

		//
		//  Instance Reading API Calls
		//

		/// <summary>
		///		sdaiGetADBType                                          (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetADBType&lang=CS64)
		///
		///	This call can be used to get the used type within this ADB type.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetADBType")]
		public static extern int_t sdaiGetADBType(int_t ADB);

		/// <summary>
		///		sdaiGetADBTypePath                                      (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetADBTypePath&lang=CS64)
		///
		///	This call can be used to get the path of an ADB type.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetADBTypePath")]
		public static extern IntPtr sdaiGetADBTypePath(int_t ADB, int_t typeNameNumber);

		/// <summary>
		///		sdaiGetADBValue                                         (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetADBValue&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to get and
		///	value argument where the caller should provide a buffer, and the function will write the result to.
		///
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiGetADBValue, and it works similarly for all get-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///	The Table 2 shows what valueType can be fulfilled depending on actual model data.
		///	On success get-function will return non-zero. More precisely, according to ISO 10303-24-2001 on success they return content of
		///	value argument (*value) for sdaiADB, sdaiAGGR, or sdaiINSTANCE or value argument itself for other types (it has no useful meaning for C#).
		///	All get-functions return NULL and set value to 0 if model data are incompatible with requested valueType.
		///	Furthermore:
		///	- for unset ($) data all get-functions return NULL and set value to 0, except when valueType = sdaiEXPRESSSTRING
		///	- for derived (*), depending on engiEnableDerivedAttributes, and except valueType = sdaiEXPRESSSTRING:
		///	   -- either calculate and follow these rues for calculated value
		///	   -- or handles it as unset ($)
		///	- if valueType = sdaiEXPRESSSTRING and data is unset ($) or derived (*), get-function will return NULL but set value to "$" or "*" respectively for any engiEnableDerivedAttributes state
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiGetADBValue but valid for all get-functions)
		///
		///	valueType				C/C++												C#
		///
		///	sdaiINTEGER				int_t val;											int_t val;
		///							sdaiGetADBValue (ADB, sdaiINTEGER, &val);			IFCEngine.sdaiGetADBValue (ADB, IFCEngine.sdaiINTEGER, out val);
		///
		///	sdaiREAL or sdaiNUMBER	double val;											double val;
		///							sdaiGetADBValue (ADB, sdaiREAL, &val);				IFCEngine.sdaiGetADBValue (ADB, IFCEngine.sdaiREAL, out val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val;									bool val;
		///							sdaiGetADBValue (ADB, sdaiBOOLEAN, &val);			IFCEngine.sdaiGetADBValue (ADB, IFCEngine.sdaiBOOLEAN, out val);
		///
		///	sdaiLOGICAL				const TCHAR* val;									string val;
		///							sdaiGetADBValue (ADB, sdaiLOGICAL, &val);			IFCEngine.sdaiGetADBValue (ADB, IFCEngine.sdaiLOGICAL, out val);
		///
		///	sdaiENUM				const TCHAR* val;									string val;
		///							sdaiGetADBValue (ADB, sdaiENUM, &val);				IFCEngine.sdaiGetADBValue (ADB, IFCEngine.sdaiENUM, out val);
		///
		///	sdaiBINARY				const TCHAR* val;									string val;
		///							sdaiGetADBValue (ADB, sdaiBINARY, &val);			IFCEngine.sdaiGetADBValue (ADB, IFCEngine.sdaiBINARY, out val);
		///
		///	sdaiSTRING				const char* val;									string val;
		///							sdaiGetADBValue (ADB, sdaiSTRING, &val);			IFCEngine.sdaiGetADBValue (ADB, IFCEngine.sdaiSTRING, out val);
		///
		///	sdaiUNICODE				const wchar_t* val;									string val;
		///							sdaiGetADBValue (ADB, sdaiUNICODE, &val);			IFCEngine.sdaiGetADBValue (ADB, IFCEngine.sdaiUNICODE, out val);
		///
		///	sdaiEXPRESSSTRING		const char* val;									string val;
		///							sdaiGetADBValue (ADB, sdaiEXPRESSSTRING, &val);		IFCEngine.sdaiGetADBValue (ADB, IFCEngine.sdaiEXPRESSSTRING, out val);
		///
		///	sdaiINSTANCE			SdaiInstance val;									int_t val;
		///							sdaiGetADBValue (ADB, sdaiINSTANCE, &val);			IFCEngine.sdaiGetADBValue (ADB, IFCEngine.sdaiINSTANCE, out val);
		///
		///	sdaiAGGR				SdaiAggr aggr;										int_t aggr;
		///							sdaiGetADBValue (ADB, sdaiAGGR, &aggr);				IFCEngine.sdaiGetADBValue (ADB, IFCEngine.sdaiAGGR, out aggr);
		///
		///	sdaiADB					SdaiADB adb = sdaiCreateEmptyADB();					int_t adb = IFCEngine.sdaiCreateEmptyADB();
		///							sdaiGetADBValue (ADB, sdaiADB, adb);				IFCEngine.sdaiGetADBValue (ADB, IFCEngine.sdaiADB, adb);
		///							...													...
		///							sdaiDeleteADB (adb);	//	optional				IFCEngine.sdaiDeleteADB (adb);	//	optional
		///
		///							SdaiADB adb = nullptr;								int_t adb = 0;	//	it is important to initialize
		///							sdaiGetADBValue (ADB, sdaiADB, &adb);				IFCEngine.sdaiGetADBValue (ADB, IFCEngine.sdaiADB, out adb);
		///							...													...
		///							sdaiDeleteADB (adb);	//	optional				IFCEngine.sdaiDeleteADB (adb);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiCreateEmptyADB and sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list
		///	sdaiINTEGER			Yes			Yes *		 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			Yes			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			Yes			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiSTRING			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiUNICODE			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiEXPRESSSTRING	Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes
		///
		///	(Non-standard extensions) sdaiGetADBValue: sdaiADB is allowed and will success when sdaiGetADBTypePath is not NULL, returning ABD value has type path element removed.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetADBValue")]
		public static extern int_t sdaiGetADBValue(int_t ADB, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] out bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetADBValue")]
		public static extern int_t sdaiGetADBValue(int_t ADB, int_t valueType, out int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetADBValue")]
		public static extern int_t sdaiGetADBValue(int_t ADB, int_t valueType, out double value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetADBValue")]
		public static extern int_t sdaiGetADBValue(int_t ADB, int_t valueType, out IntPtr value);

		public static int_t sdaiGetADBValue(int_t ADB, int_t valueType, out string value)
		{
			value = string.Empty;
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				IntPtr ptr = IntPtr.Zero;
				var ret = sdaiGetADBValue(ADB, valueType, out ptr);
				if (ret != 0 && ptr != IntPtr.Zero)
				{
					value = marshalPtrToString(valueType, ptr) ?? string.Empty;
					return ret;
				}
			}
			return 0;
		}

		/// <summary>
		///		sdaiPutADBValue                                         (https://rdf.bg/ifcdoc/index.html?topic=sdaiPutADBValue&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to put
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiPutADBValue, and it works similarly for all put-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiPutADBValue but valid for all put-functions)
		///
		///	valueType				C/C++														C#
		///
		///	sdaiINTEGER				int_t val = 123;											int_t val = 123;
		///							sdaiPutADBValue (ADB, sdaiINTEGER, &val);					IFCEngine.sdaiPutADBValue (ADB, IFCEngine.sdaiINTEGER, ref val);
		///
		///	sdaiREAL or sdaiNUMBER	double val = 123.456;										double val = 123.456;
		///							sdaiPutADBValue (ADB, sdaiREAL, &val);						IFCEngine.sdaiPutADBValue (ADB, IFCEngine.sdaiREAL, ref val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val = sdaiTRUE;									bool val = true;
		///							sdaiPutADBValue (ADB, sdaiBOOLEAN, &val);					IFCEngine.sdaiPutADBValue (ADB, IFCEngine.sdaiBOOLEAN, ref val);
		///
		///	sdaiLOGICAL				const TCHAR* val = "U";										string val = "U";
		///							sdaiPutADBValue (ADB, sdaiLOGICAL, val);					IFCEngine.sdaiPutADBValue (ADB, IFCEngine.sdaiLOGICAL, val);
		///
		///	sdaiENUM				const TCHAR* val = "NOTDEFINED";							string val = "NOTDEFINED";
		///							sdaiPutADBValue (ADB, sdaiENUM, val);						IFCEngine.sdaiPutADBValue (ADB, IFCEngine.sdaiENUM, val);
		///
		///	sdaiBINARY				const TCHAR* val = "0123456ABC";							string val = "0123456ABC";
		///							sdaiPutADBValue (ADB, sdaiBINARY, val);						IFCEngine.sdaiPutADBValue (ADB, IFCEngine.sdaiBINARY, val);
		///
		///	sdaiSTRING				const char* val = "My Simple String";						string val = "My Simple String";
		///							sdaiPutADBValue (ADB, sdaiSTRING, val);						IFCEngine.sdaiPutADBValue (ADB, IFCEngine.sdaiSTRING, val);
		///
		///	sdaiUNICODE				const wchar_t* val = L"Any Unicode String";					string val = "Any Unicode String";
		///							sdaiPutADBValue (ADB, sdaiUNICODE, val);					IFCEngine.sdaiPutADBValue (ADB, IFCEngine.sdaiUNICODE, val);
		///
		///	sdaiEXPRESSSTRING		const char* val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";	string val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";
		///							sdaiPutADBValue (ADB, sdaiEXPRESSSTRING, val);				IFCEngine.sdaiPutADBValue (ADB, IFCEngine.sdaiEXPRESSSTRING, val);
		///
		///	sdaiINSTANCE			SdaiInstance val = sdaiCreateInstanceBN (model, "IFCSITE");	int_t val = IFCEngine.sdaiCreateInstanceBN (model, "IFCSITE");
		///							sdaiPutADBValue (ADB, sdaiINSTANCE, val);					IFCEngine.sdaiPutADBValue (ADB, IFCEngine.sdaiINSTANCE, val);
		///
		///	sdaiAGGR				SdaiAggr val = sdaiCreateAggr (inst, 0);					int_t val = sdaiCreateAggr (inst, 0);
		///							sdaiPutAttr (val, sdaiINSTANCE, inst);						IFCEngine.sdaiPutAttr (val, IFCEngine.sdaiINSTANCE, inst);
		///							sdaiPutADBValue (ADB, sdaiAGGR, val);						IFCEngine.sdaiPutADBValue (ADB, IFCEngine.sdaiAGGR, val);
		///
		///	sdaiADB					int_t integerValue = 123;									int_t integerValue = 123;	
		///							SdaiADB val = sdaiCreateADB (sdaiINTEGER, &integerValue);	int_t val = IFCEngine.sdaiCreateADB (IFCEngine.sdaiINTEGER, ref integerValue);
		///							sdaiPutADBTypePath (val, 1, "IFCINTEGER");					IFCEngine.sdaiPutADBTypePath (val, 1, "IFCINTEGER");
		///							sdaiPutADBValue (ADB, sdaiADB, val);						IFCEngine.sdaiPutADBValue (ADB, IFCEngine.sdaiADB, val);	
		///							...															...
		///							sdaiDeleteADB (val);	//	optional						IFCEngine.sdaiDeleteADB (val);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list		 $ (empty)
		///	sdaiINTEGER			Yes			 .			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			 .			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			 . 			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .			 .
		///	sdaiSTRING			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiUNICODE			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiEXPRESSSTRING	 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiPutADBValue")]
		public static extern void sdaiPutADBValue(int_t ADB, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutADBValue")]
		public static extern void sdaiPutADBValue(int_t ADB, int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutADBValue")]
		public static extern void sdaiPutADBValue(int_t ADB, int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutADBValue")]
		public static extern void sdaiPutADBValue(int_t ADB, int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutADBValue")]
		public static extern void sdaiPutADBValue(int_t ADB, int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutADBValue")]
		public static extern void sdaiPutADBValue(int_t ADB, int_t valueType, byte[] value);

		public static void sdaiPutADBValue(int_t ADB, int_t valueType, string value)
		{
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				var bytes = stringToBytes(valueType, value);
				if (bytes != null)
				{
					sdaiPutADBValue(ADB, valueType, bytes);
				}
			}
		}

		/// <summary>
		///		sdaiCreateEmptyADB                                      (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateEmptyADB&lang=CS64)
		///
		///	Creates an empty ADB (Attribute Data Block).
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateEmptyADB")]
		public static extern int_t sdaiCreateEmptyADB();

		/// <summary>
		///		sdaiDeleteADB                                           (https://rdf.bg/ifcdoc/index.html?topic=sdaiDeleteADB&lang=CS64)
		///
		///	Deletes an ADB (Attribute Data Block).
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiDeleteADB")]
		public static extern void sdaiDeleteADB(int_t ADB);

		/// <summary>
		///		sdaiGetAggrByIndex                                      (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetAggrByIndex&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to get and
		///	value argument where the caller should provide a buffer, and the function will write the result to.
		///
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiGetAggrByIndex, and it works similarly for all get-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///	The Table 2 shows what valueType can be fulfilled depending on actual model data.
		///	On success get-function will return non-zero. More precisely, according to ISO 10303-24-2001 on success they return content of
		///	value argument (*value) for sdaiADB, sdaiAGGR, or sdaiINSTANCE or value argument itself for other types (it has no useful meaning for C#).
		///	All get-functions return NULL and set value to 0 if model data are incompatible with requested valueType.
		///	Furthermore:
		///	- for unset ($) data all get-functions return NULL and set value to 0, except when valueType = sdaiEXPRESSSTRING
		///	- for derived (*), depending on engiEnableDerivedAttributes, and except valueType = sdaiEXPRESSSTRING:
		///	   -- either calculate and follow these rues for calculated value
		///	   -- or handles it as unset ($)
		///	- if valueType = sdaiEXPRESSSTRING and data is unset ($) or derived (*), get-function will return NULL but set value to "$" or "*" respectively for any engiEnableDerivedAttributes state
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiGetAggrByIndex but valid for all get-functions)
		///
		///	valueType				C/C++																C#
		///
		///	sdaiINTEGER				int_t val;															int_t val;
		///							sdaiGetAggrByIndex (aggregate, index, sdaiINTEGER, &val);			IFCEngine.sdaiGetAggrByIndex (aggregate, index, IFCEngine.sdaiINTEGER, out val);
		///
		///	sdaiREAL or sdaiNUMBER	double val;															double val;
		///							sdaiGetAggrByIndex (aggregate, index, sdaiREAL, &val);				IFCEngine.sdaiGetAggrByIndex (aggregate, index, IFCEngine.sdaiREAL, out val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val;													bool val;
		///							sdaiGetAggrByIndex (aggregate, index, sdaiBOOLEAN, &val);			IFCEngine.sdaiGetAggrByIndex (aggregate, index, IFCEngine.sdaiBOOLEAN, out val);
		///
		///	sdaiLOGICAL				const TCHAR* val;													string val;
		///							sdaiGetAggrByIndex (aggregate, index, sdaiLOGICAL, &val);			IFCEngine.sdaiGetAggrByIndex (aggregate, index, IFCEngine.sdaiLOGICAL, out val);
		///
		///	sdaiENUM				const TCHAR* val;													string val;
		///							sdaiGetAggrByIndex (aggregate, index, sdaiENUM, &val);				IFCEngine.sdaiGetAggrByIndex (aggregate, index, IFCEngine.sdaiENUM, out val);
		///
		///	sdaiBINARY				const TCHAR* val;													string val;
		///							sdaiGetAggrByIndex (aggregate, index, sdaiBINARY, &val);			IFCEngine.sdaiGetAggrByIndex (aggregate, index, IFCEngine.sdaiBINARY, out val);
		///
		///	sdaiSTRING				const char* val;													string val;
		///							sdaiGetAggrByIndex (aggregate, index, sdaiSTRING, &val);			IFCEngine.sdaiGetAggrByIndex (aggregate, index, IFCEngine.sdaiSTRING, out val);
		///
		///	sdaiUNICODE				const wchar_t* val;													string val;
		///							sdaiGetAggrByIndex (aggregate, index, sdaiUNICODE, &val);			IFCEngine.sdaiGetAggrByIndex (aggregate, index, IFCEngine.sdaiUNICODE, out val);
		///
		///	sdaiEXPRESSSTRING		const char* val;													string val;
		///							sdaiGetAggrByIndex (aggregate, index, sdaiEXPRESSSTRING, &val);		IFCEngine.sdaiGetAggrByIndex (aggregate, index, IFCEngine.sdaiEXPRESSSTRING, out val);
		///
		///	sdaiINSTANCE			SdaiInstance val;													int_t val;
		///							sdaiGetAggrByIndex (aggregate, index, sdaiINSTANCE, &val);			IFCEngine.sdaiGetAggrByIndex (aggregate, index, IFCEngine.sdaiINSTANCE, out val);
		///
		///	sdaiAGGR				SdaiAggr aggr;														int_t aggr;
		///							sdaiGetAggrByIndex (aggregate, index, sdaiAGGR, &aggr);				IFCEngine.sdaiGetAggrByIndex (aggregate, index, IFCEngine.sdaiAGGR, out aggr);
		///
		///	sdaiADB					SdaiADB adb = sdaiCreateEmptyADB();									int_t adb = IFCEngine.sdaiCreateEmptyADB();
		///							sdaiGetAggrByIndex (aggregate, index, sdaiADB, adb);				IFCEngine.sdaiGetAggrByIndex (aggregate, index, IFCEngine.sdaiADB, adb);
		///							...																	...
		///							sdaiDeleteADB (adb);	//	optional								IFCEngine.sdaiDeleteADB (adb);	//	optional
		///
		///							SdaiADB adb = nullptr;												int_t adb = 0;	//	it is important to initialize
		///							sdaiGetAggrByIndex (aggregate, index, sdaiADB, &adb);				IFCEngine.sdaiGetAggrByIndex (aggregate, index, IFCEngine.sdaiADB, out adb);
		///							...																	...
		///							sdaiDeleteADB (adb);	//	optional								IFCEngine.sdaiDeleteADB (adb);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiCreateEmptyADB and sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list
		///	sdaiINTEGER			Yes			Yes *		 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			Yes			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			Yes			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiSTRING			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiUNICODE			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiEXPRESSSTRING	Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes
		///
		///	(Non-standard extensions) sdaiGetADBValue: sdaiADB is allowed and will success when sdaiGetADBTypePath is not NULL, returning ABD value has type path element removed.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetAggrByIndex")]
		public static extern int_t sdaiGetAggrByIndex(int_t aggregate, int_t index, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] out bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAggrByIndex")]
		public static extern int_t sdaiGetAggrByIndex(int_t aggregate, int_t index, int_t valueType, out int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAggrByIndex")]
		public static extern int_t sdaiGetAggrByIndex(int_t aggregate, int_t index, int_t valueType, out double value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAggrByIndex")]
		public static extern int_t sdaiGetAggrByIndex(int_t aggregate, int_t index, int_t valueType, out IntPtr value);

		public static int_t sdaiGetAggrByIndex(int_t aggregate, int_t index, int_t valueType, out string value)
		{
			value = string.Empty;
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				IntPtr ptr = IntPtr.Zero;
				var ret = sdaiGetAggrByIndex(aggregate, index, valueType, out ptr);
				if (ret != 0 && ptr != IntPtr.Zero)
				{
					value = marshalPtrToString(valueType, ptr) ?? string.Empty;
					return ret;
				}
			}
			return 0;
		}

		/// <summary>
		///		sdaiPutAggrByIndex                                      (https://rdf.bg/ifcdoc/index.html?topic=sdaiPutAggrByIndex&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to put
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiPutAggrByIndex, and it works similarly for all put-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiPutAggrByIndex but valid for all put-functions)
		///
		///	valueType				C/C++															C#
		///
		///	sdaiINTEGER				int_t val = 123;												int_t val = 123;
		///							sdaiPutAggrByIndex (aggregate, index, sdaiINTEGER, &val);		IFCEngine.sdaiPutAggrByIndex (aggregate, index, IFCEngine.sdaiINTEGER, ref val);
		///
		///	sdaiREAL or sdaiNUMBER	double val = 123.456;											double val = 123.456;
		///							sdaiPutAggrByIndex (aggregate, index, sdaiREAL, &val);			IFCEngine.sdaiPutAggrByIndex (aggregate, index, IFCEngine.sdaiREAL, ref val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val = sdaiTRUE;										bool val = true;
		///							sdaiPutAggrByIndex (aggregate, index, sdaiBOOLEAN, &val);		IFCEngine.sdaiPutAggrByIndex (aggregate, index, IFCEngine.sdaiBOOLEAN, ref val);
		///
		///	sdaiLOGICAL				const TCHAR* val = "U";											string val = "U";
		///							sdaiPutAggrByIndex (aggregate, index, sdaiLOGICAL, val);		IFCEngine.sdaiPutAggrByIndex (aggregate, index, IFCEngine.sdaiLOGICAL, val);
		///
		///	sdaiENUM				const TCHAR* val = "NOTDEFINED";								string val = "NOTDEFINED";
		///							sdaiPutAggrByIndex (aggregate, index, sdaiENUM, val);			IFCEngine.sdaiPutAggrByIndex (aggregate, index, IFCEngine.sdaiENUM, val);
		///
		///	sdaiBINARY				const TCHAR* val = "0123456ABC";								string val = "0123456ABC";
		///							sdaiPutAggrByIndex (aggregate, index, sdaiBINARY, val);			IFCEngine.sdaiPutAggrByIndex (aggregate, index, IFCEngine.sdaiBINARY, val);
		///
		///	sdaiSTRING				const char* val = "My Simple String";							string val = "My Simple String";
		///							sdaiPutAggrByIndex (aggregate, index, sdaiSTRING, val);			IFCEngine.sdaiPutAggrByIndex (aggregate, index, IFCEngine.sdaiSTRING, val);
		///
		///	sdaiUNICODE				const wchar_t* val = L"Any Unicode String";						string val = "Any Unicode String";
		///							sdaiPutAggrByIndex (aggregate, index, sdaiUNICODE, val);		IFCEngine.sdaiPutAggrByIndex (aggregate, index, IFCEngine.sdaiUNICODE, val);
		///
		///	sdaiEXPRESSSTRING		const char* val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";		string val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";
		///							sdaiPutAggrByIndex (aggregate, index, sdaiEXPRESSSTRING, val);	IFCEngine.sdaiPutAggrByIndex (aggregate, index, IFCEngine.sdaiEXPRESSSTRING, val);
		///
		///	sdaiINSTANCE			SdaiInstance val = sdaiCreateInstanceBN (model, "IFCSITE");		int_t val = IFCEngine.sdaiCreateInstanceBN (model, "IFCSITE");
		///							sdaiPutAggrByIndex (aggregate, index, sdaiINSTANCE, val);		IFCEngine.sdaiPutAggrByIndex (aggregate, index, IFCEngine.sdaiINSTANCE, val);
		///
		///	sdaiAGGR				SdaiAggr val = sdaiCreateAggr (inst, 0);						int_t val = sdaiCreateAggr (inst, 0);
		///							sdaiPutAttr (val, sdaiINSTANCE, inst);							IFCEngine.sdaiPutAttr (val, IFCEngine.sdaiINSTANCE, inst);
		///							sdaiPutAggrByIndex (aggregate, index, sdaiAGGR, val);			IFCEngine.sdaiPutAggrByIndex (aggregate, index, IFCEngine.sdaiAGGR, val);
		///
		///	sdaiADB					int_t integerValue = 123;										int_t integerValue = 123;	
		///							SdaiADB val = sdaiCreateADB (sdaiINTEGER, &integerValue);		int_t val = IFCEngine.sdaiCreateADB (IFCEngine.sdaiINTEGER, ref integerValue);
		///							sdaiPutADBTypePath (val, 1, "IFCINTEGER");						IFCEngine.sdaiPutADBTypePath (val, 1, "IFCINTEGER");
		///							sdaiPutAggrByIndex (aggregate, index, sdaiADB, val);			IFCEngine.sdaiPutAggrByIndex (aggregate, index, IFCEngine.sdaiADB, val);	
		///							...																...
		///							sdaiDeleteADB (val);	//	optional							IFCEngine.sdaiDeleteADB (val);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list		 $ (empty)
		///	sdaiINTEGER			Yes			 .			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			 .			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			 . 			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .			 .
		///	sdaiSTRING			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiUNICODE			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiEXPRESSSTRING	 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiPutAggrByIndex")]
		public static extern void sdaiPutAggrByIndex(int_t aggregate, int_t index, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAggrByIndex")]
		public static extern void sdaiPutAggrByIndex(int_t aggregate, int_t index, int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAggrByIndex")]
		public static extern void sdaiPutAggrByIndex(int_t aggregate, int_t index, int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAggrByIndex")]
		public static extern void sdaiPutAggrByIndex(int_t aggregate, int_t index, int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAggrByIndex")]
		public static extern void sdaiPutAggrByIndex(int_t aggregate, int_t index, int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAggrByIndex")]
		public static extern void sdaiPutAggrByIndex(int_t aggregate, int_t index, int_t valueType, byte[] value);

		public static void sdaiPutAggrByIndex(int_t aggregate, int_t index, int_t valueType, string value)
		{
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				var bytes = stringToBytes(valueType, value);
				if (bytes != null)
				{
					sdaiPutAggrByIndex(aggregate, index, valueType, bytes);
				}
			}
		}

		/// <summary>
		///		engiGetAggrType                                         (https://rdf.bg/ifcdoc/index.html?topic=engiGetAggrType&lang=CS64)
		///
		///	This call returns the type used within an aggregation according to the instance (independent of the schema definition)
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAggrType")]
		public static extern void engiGetAggrType(int_t aggregate, out int_t aggregateType);

		/// <summary>
		///		engiGetAggrTypex                                        (https://rdf.bg/ifcdoc/index.html?topic=engiGetAggrTypex&lang=CS64)
		///
		///	This call returns the type used within an aggregation according to the instance (independent of the schema definition)
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAggrTypex")]
		public static extern void engiGetAggrTypex(int_t aggregate, out int_t aggregateType);

		/// <summary>
		///		sdaiGetAttr                                             (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetAttr&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to get and
		///	value argument where the caller should provide a buffer, and the function will write the result to.
		///
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiGetAttr, and it works similarly for all get-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///	The Table 2 shows what valueType can be fulfilled depending on actual model data.
		///	On success get-function will return non-zero. More precisely, according to ISO 10303-24-2001 on success they return content of
		///	value argument (*value) for sdaiADB, sdaiAGGR, or sdaiINSTANCE or value argument itself for other types (it has no useful meaning for C#).
		///	All get-functions return NULL and set value to 0 if model data are incompatible with requested valueType.
		///	Furthermore:
		///	- for unset ($) data all get-functions return NULL and set value to 0, except when valueType = sdaiEXPRESSSTRING
		///	- for derived (*), depending on engiEnableDerivedAttributes, and except valueType = sdaiEXPRESSSTRING:
		///	   -- either calculate and follow these rues for calculated value
		///	   -- or handles it as unset ($)
		///	- if valueType = sdaiEXPRESSSTRING and data is unset ($) or derived (*), get-function will return NULL but set value to "$" or "*" respectively for any engiEnableDerivedAttributes state
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiGetAttr but valid for all get-functions)
		///
		///	valueType				C/C++															C#
		///
		///	sdaiINTEGER				int_t val;														int_t val;
		///							sdaiGetAttr (instance, attribute, sdaiINTEGER, &val);			IFCEngine.sdaiGetAttr (instance, attribute, IFCEngine.sdaiINTEGER, out val);
		///
		///	sdaiREAL or sdaiNUMBER	double val;														double val;
		///							sdaiGetAttr (instance, attribute, sdaiREAL, &val);				IFCEngine.sdaiGetAttr (instance, attribute, IFCEngine.sdaiREAL, out val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val;												bool val;
		///							sdaiGetAttr (instance, attribute, sdaiBOOLEAN, &val);			IFCEngine.sdaiGetAttr (instance, attribute, IFCEngine.sdaiBOOLEAN, out val);
		///
		///	sdaiLOGICAL				const TCHAR* val;												string val;
		///							sdaiGetAttr (instance, attribute, sdaiLOGICAL, &val);			IFCEngine.sdaiGetAttr (instance, attribute, IFCEngine.sdaiLOGICAL, out val);
		///
		///	sdaiENUM				const TCHAR* val;												string val;
		///							sdaiGetAttr (instance, attribute, sdaiENUM, &val);				IFCEngine.sdaiGetAttr (instance, attribute, IFCEngine.sdaiENUM, out val);
		///
		///	sdaiBINARY				const TCHAR* val;												string val;
		///							sdaiGetAttr (instance, attribute, sdaiBINARY, &val);			IFCEngine.sdaiGetAttr (instance, attribute, IFCEngine.sdaiBINARY, out val);
		///
		///	sdaiSTRING				const char* val;												string val;
		///							sdaiGetAttr (instance, attribute, sdaiSTRING, &val);			IFCEngine.sdaiGetAttr (instance, attribute, IFCEngine.sdaiSTRING, out val);
		///
		///	sdaiUNICODE				const wchar_t* val;												string val;
		///							sdaiGetAttr (instance, attribute, sdaiUNICODE, &val);			IFCEngine.sdaiGetAttr (instance, attribute, IFCEngine.sdaiUNICODE, out val);
		///
		///	sdaiEXPRESSSTRING		const char* val;												string val;
		///							sdaiGetAttr (instance, attribute, sdaiEXPRESSSTRING, &val);		IFCEngine.sdaiGetAttr (instance, attribute, IFCEngine.sdaiEXPRESSSTRING, out val);
		///
		///	sdaiINSTANCE			SdaiInstance val;												int_t val;
		///							sdaiGetAttr (instance, attribute, sdaiINSTANCE, &val);			IFCEngine.sdaiGetAttr (instance, attribute, IFCEngine.sdaiINSTANCE, out val);
		///
		///	sdaiAGGR				SdaiAggr aggr;													int_t aggr;
		///							sdaiGetAttr (instance, attribute, sdaiAGGR, &aggr);				IFCEngine.sdaiGetAttr (instance, attribute, IFCEngine.sdaiAGGR, out aggr);
		///
		///	sdaiADB					SdaiADB adb = sdaiCreateEmptyADB();								int_t adb = IFCEngine.sdaiCreateEmptyADB();
		///							sdaiGetAttr (instance, attribute, sdaiADB, adb);				IFCEngine.sdaiGetAttr (instance, attribute, IFCEngine.sdaiADB, adb);
		///							...																...
		///							sdaiDeleteADB (adb);	//	optional							IFCEngine.sdaiDeleteADB (adb);	//	optional
		///
		///							SdaiADB adb = nullptr;											int_t adb = 0;	//	it is important to initialize
		///							sdaiGetAttr (instance, attribute, sdaiADB, &adb);				IFCEngine.sdaiGetAttr (instance, attribute, IFCEngine.sdaiADB, out adb);
		///							...																...
		///							sdaiDeleteADB (adb);	//	optional							IFCEngine.sdaiDeleteADB (adb);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiCreateEmptyADB and sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list
		///	sdaiINTEGER			Yes			Yes *		 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			Yes			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			Yes			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiSTRING			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiUNICODE			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiEXPRESSSTRING	Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes
		///
		///	(Non-standard extensions) sdaiGetADBValue: sdaiADB is allowed and will success when sdaiGetADBTypePath is not NULL, returning ABD value has type path element removed.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetAttr")]
		public static extern int_t sdaiGetAttr(int_t instance, int_t attribute, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] out bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAttr")]
		public static extern int_t sdaiGetAttr(int_t instance, int_t attribute, int_t valueType, out int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAttr")]
		public static extern int_t sdaiGetAttr(int_t instance, int_t attribute, int_t valueType, out double value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAttr")]
		public static extern int_t sdaiGetAttr(int_t instance, int_t attribute, int_t valueType, out IntPtr value);

		public static int_t sdaiGetAttr(int_t instance, int_t attribute, int_t valueType, out string value)
		{
			value = string.Empty;
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				IntPtr ptr = IntPtr.Zero;
				var ret = sdaiGetAttr(instance, attribute, valueType, out ptr);
				if (ret != 0 && ptr != IntPtr.Zero)
				{
					value = marshalPtrToString(valueType, ptr) ?? string.Empty;
					return ret;
				}
			}
			return 0;
		}

		/// <summary>
		///		sdaiGetAttrBN                                           (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetAttrBN&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to get and
		///	value argument where the caller should provide a buffer, and the function will write the result to.
		///
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiGetAttrBN, and it works similarly for all get-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///	The Table 2 shows what valueType can be fulfilled depending on actual model data.
		///	On success get-function will return non-zero. More precisely, according to ISO 10303-24-2001 on success they return content of
		///	value argument (*value) for sdaiADB, sdaiAGGR, or sdaiINSTANCE or value argument itself for other types (it has no useful meaning for C#).
		///	All get-functions return NULL and set value to 0 if model data are incompatible with requested valueType.
		///	Furthermore:
		///	- for unset ($) data all get-functions return NULL and set value to 0, except when valueType = sdaiEXPRESSSTRING
		///	- for derived (*), depending on engiEnableDerivedAttributes, and except valueType = sdaiEXPRESSSTRING:
		///	   -- either calculate and follow these rues for calculated value
		///	   -- or handles it as unset ($)
		///	- if valueType = sdaiEXPRESSSTRING and data is unset ($) or derived (*), get-function will return NULL but set value to "$" or "*" respectively for any engiEnableDerivedAttributes state
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiGetAttrBN but valid for all get-functions)
		///
		///	valueType				C/C++																C#
		///
		///	sdaiINTEGER				int_t val;															int_t val;
		///							sdaiGetAttrBN (instance, "attrName", sdaiINTEGER, &val);			IFCEngine.sdaiGetAttrBN (instance, "attrName", IFCEngine.sdaiINTEGER, out val);
		///
		///	sdaiREAL or sdaiNUMBER	double val;															double val;
		///							sdaiGetAttrBN (instance, "attrName", sdaiREAL, &val);				IFCEngine.sdaiGetAttrBN (instance, "attrName", IFCEngine.sdaiREAL, out val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val;													bool val;
		///							sdaiGetAttrBN (instance, "attrName", sdaiBOOLEAN, &val);			IFCEngine.sdaiGetAttrBN (instance, "attrName", IFCEngine.sdaiBOOLEAN, out val);
		///
		///	sdaiLOGICAL				const TCHAR* val;													string val;
		///							sdaiGetAttrBN (instance, "attrName", sdaiLOGICAL, &val);			IFCEngine.sdaiGetAttrBN (instance, "attrName", IFCEngine.sdaiLOGICAL, out val);
		///
		///	sdaiENUM				const TCHAR* val;													string val;
		///							sdaiGetAttrBN (instance, "attrName", sdaiENUM, &val);				IFCEngine.sdaiGetAttrBN (instance, "attrName", IFCEngine.sdaiENUM, out val);
		///
		///	sdaiBINARY				const TCHAR* val;													string val;
		///							sdaiGetAttrBN (instance, "attrName", sdaiBINARY, &val);				IFCEngine.sdaiGetAttrBN (instance, "attrName", IFCEngine.sdaiBINARY, out val);
		///
		///	sdaiSTRING				const char* val;													string val;
		///							sdaiGetAttrBN (instance, "attrName", sdaiSTRING, &val);				IFCEngine.sdaiGetAttrBN (instance, "attrName", IFCEngine.sdaiSTRING, out val);
		///
		///	sdaiUNICODE				const wchar_t* val;													string val;
		///							sdaiGetAttrBN (instance, "attrName", sdaiUNICODE, &val);			IFCEngine.sdaiGetAttrBN (instance, "attrName", IFCEngine.sdaiUNICODE, out val);
		///
		///	sdaiEXPRESSSTRING		const char* val;													string val;
		///							sdaiGetAttrBN (instance, "attrName", sdaiEXPRESSSTRING, &val);		IFCEngine.sdaiGetAttrBN (instance, "attrName", IFCEngine.sdaiEXPRESSSTRING, out val);
		///
		///	sdaiINSTANCE			SdaiInstance val;													int_t val;
		///							sdaiGetAttrBN (instance, "attrName", sdaiINSTANCE, &val);			IFCEngine.sdaiGetAttrBN (instance, "attrName", IFCEngine.sdaiINSTANCE, out val);
		///
		///	sdaiAGGR				SdaiAggr aggr;														int_t aggr;
		///							sdaiGetAttrBN (instance, "attrName", sdaiAGGR, &aggr);				IFCEngine.sdaiGetAttrBN (instance, "attrName", IFCEngine.sdaiAGGR, out aggr);
		///
		///	sdaiADB					SdaiADB adb = sdaiCreateEmptyADB();									int_t adb = IFCEngine.sdaiCreateEmptyADB();
		///							sdaiGetAttrBN (instance, "attrName", sdaiADB, adb);					IFCEngine.sdaiGetAttrBN (instance, "attrName", IFCEngine.sdaiADB, adb);
		///							...																	...
		///							sdaiDeleteADB (adb);	//	optional								IFCEngine.sdaiDeleteADB (adb);	//	optional
		///
		///							SdaiADB adb = nullptr;												int_t adb = 0;	//	it is important to initialize
		///							sdaiGetAttrBN (instance, "attrName", sdaiADB, &adb);				IFCEngine.sdaiGetAttrBN (instance, "attrName", IFCEngine.sdaiADB, out adb);
		///							...																	...
		///							sdaiDeleteADB (adb);	//	optional								IFCEngine.sdaiDeleteADB (adb);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiCreateEmptyADB and sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list
		///	sdaiINTEGER			Yes			Yes *		 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			Yes			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			Yes			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiSTRING			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiUNICODE			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiEXPRESSSTRING	Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes
		///
		///	(Non-standard extensions) sdaiGetADBValue: sdaiADB is allowed and will success when sdaiGetADBTypePath is not NULL, returning ABD value has type path element removed.
		///
		///	Technically sdaiGetAttrBN will transform into the following call
		///		sdaiGetAttr(
		///				instance,
		///				sdaiGetAttrDefinition(
		///						sdaiGetInstanceType(
		///								instance
		///							),
		///						attributeName
		///					),
		///				valueType,
		///				value
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetAttrBN")]
		public static extern int_t sdaiGetAttrBN(int_t instance, string attributeName, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] out bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAttrBN")]
		public static extern int_t sdaiGetAttrBN(int_t instance, string attributeName, int_t valueType, out int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAttrBN")]
		public static extern int_t sdaiGetAttrBN(int_t instance, string attributeName, int_t valueType, out double value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAttrBN")]
		public static extern int_t sdaiGetAttrBN(int_t instance, string attributeName, int_t valueType, out IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAttrBN")]
		public static extern int_t sdaiGetAttrBN(int_t instance, byte[] attributeName, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] out bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAttrBN")]
		public static extern int_t sdaiGetAttrBN(int_t instance, byte[] attributeName, int_t valueType, out int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAttrBN")]
		public static extern int_t sdaiGetAttrBN(int_t instance, byte[] attributeName, int_t valueType, out double value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAttrBN")]
		public static extern int_t sdaiGetAttrBN(int_t instance, byte[] attributeName, int_t valueType, out IntPtr value);

		public static int_t sdaiGetAttrBN(int_t instance, string attributeName, int_t valueType, out string value)
		{
			value = string.Empty;
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				IntPtr ptr = IntPtr.Zero;
				var ret = sdaiGetAttrBN(instance, attributeName, valueType, out ptr);
				if (ret != 0 && ptr != IntPtr.Zero)
				{
					value = marshalPtrToString(valueType, ptr) ?? string.Empty;
					return ret;
				}
			}
			return 0;
		}

		/// <summary>
		///		sdaiGetAttrBNUnicode                                    (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetAttrBNUnicode&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetAttrBNUnicode")]
		public static extern int_t sdaiGetAttrBNUnicode(int_t instance, string attributeName, byte[] buffer, int_t bufferLength);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAttrBNUnicode")]
		public static extern int_t sdaiGetAttrBNUnicode(int_t instance, byte[] attributeName, byte[] buffer, int_t bufferLength);

		/// <summary>
		///		sdaiGetStringAttrBN                                     (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetStringAttrBN&lang=CS64)
		///
		///	This function is a specific version of sdaiGetAttrBN(..), where the valueType is sdaiSTRING.
		///	This call can be useful in case of specific programming languages that cannot map towards sdaiGetAttrBN(..) directly,
		///	this function is useless for languages as C, C++, C#, JAVA, VB.NET, Delphi and similar as they are able to map sdaiGetAttrBN(..) directly.
		///
		///	Technically sdaiGetStringAttrBN will transform into the following call
		///		char	* rValue = 0;
		///		sdaiGetAttr(
		///				instance,
		///				sdaiGetAttrDefinition(
		///						sdaiGetInstanceType(
		///								instance
		///							),
		///						attributeName
		///					),
		///				sdaiSTRING,
		///				&rValue
		///			);
		///		return	rValue;
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetStringAttrBN")]
		public static extern IntPtr sdaiGetStringAttrBN(int_t instance, string attributeName);

		[DllImport(libifcengine, EntryPoint = "sdaiGetStringAttrBN")]
		public static extern IntPtr sdaiGetStringAttrBN(int_t instance, byte[] attributeName);

		/// <summary>
		///		sdaiGetInstanceAttrBN                                   (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetInstanceAttrBN&lang=CS64)
		///
		///	This function is a specific version of sdaiGetAttrBN(..), where the valueType is sdaiINSTANCE.
		///	This call can be useful in case of specific programming languages that cannot map towards sdaiGetAttrBN(..) directly,
		///	this function is useless for languages as C, C++, C#, JAVA, VB.NET, Delphi and similar as they are able to map sdaiGetAttrBN(..) directly.
		///
		///	Technically sdaiGetInstanceAttrBN will transform into the following call
		///		SdaiInstance	inst = 0;
		///		sdaiGetAttr(
		///				instance,
		///				sdaiGetAttrDefinition(
		///						sdaiGetInstanceType(
		///								instance
		///							),
		///						attributeName
		///					),
		///				sdaiINSTANCE,
		///				&inst
		///			);
		///		return	inst;
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetInstanceAttrBN")]
		public static extern int_t sdaiGetInstanceAttrBN(int_t instance, string attributeName);

		[DllImport(libifcengine, EntryPoint = "sdaiGetInstanceAttrBN")]
		public static extern int_t sdaiGetInstanceAttrBN(int_t instance, byte[] attributeName);

		/// <summary>
		///		sdaiGetAggregationAttrBN                                (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetAggregationAttrBN&lang=CS64)
		///
		///	This function is a specific version of sdaiGetAttrBN(..), where the valueType is sdaiAGGR.
		///	This call can be useful in case of specific programming languages that cannot map towards sdaiGetAttrBN(..) directly,
		///	this function is useless for languages as C, C++, C#, JAVA, VB.NET, Delphi and similar as they are able to map sdaiGetAttrBN(..) directly.
		///
		///	Technically sdaiGetAggregationAttrBN will transform into the following call
		///		SdaiAggr	aggr = 0;
		///		sdaiGetAttr(
		///				instance,
		///				sdaiGetAttrDefinition(
		///						sdaiGetInstanceType(
		///								instance
		///							),
		///						attributeName
		///					),
		///				sdaiAGGR,
		///				&aggr
		///			);
		///		return	aggr;
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetAggregationAttrBN")]
		public static extern int_t sdaiGetAggregationAttrBN(int_t instance, string attributeName);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAggregationAttrBN")]
		public static extern int_t sdaiGetAggregationAttrBN(int_t instance, byte[] attributeName);

		/// <summary>
		///		sdaiGetAttrDefinition                                   (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetAttrDefinition&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetAttrDefinition")]
		public static extern int_t sdaiGetAttrDefinition(int_t entity, string attributeName);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAttrDefinition")]
		public static extern int_t sdaiGetAttrDefinition(int_t entity, byte[] attributeName);

		/// <summary>
		///		engiGetAttrTraits                                       (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrTraits&lang=CS64)
		///
		///	The function returns information how the attribute is declared in the schema.
		///	'attribute' may by a base declaration received by sdaiGetAttrDefinition, engiGetEntityAttributeByIterator, etc. or redeclaration by engiGetAttrRedeclarationByIterator.
		///	'definingEntity' is the entity which declares or re-decelerates the attribute.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrTraits")]
		public static extern void engiGetAttrTraits(int_t attribute, out IntPtr name, out int_t definingEntity, [param: MarshalAs(UnmanagedType.U1)] out bool isExplicit, [param: MarshalAs(UnmanagedType.U1)] out bool isInverse, out enum_express_data_type attrType, out int_t domainEntity, out int_t aggregationDefinition, [param: MarshalAs(UnmanagedType.U1)] out bool isOptional);

		public static void engiGetAttrTraits(int_t attribute, out string name, out int_t definingEntity, [param: MarshalAs(UnmanagedType.U1)] out bool isExplicit, [param: MarshalAs(UnmanagedType.U1)] out bool isInverse, out enum_express_data_type attrType, out int_t domainEntity, out int_t aggregationDefinition, [param: MarshalAs(UnmanagedType.U1)] out bool isOptional)
		{
			IntPtr nameIntPtr = IntPtr.Zero;
			engiGetAttrTraits(attribute, out nameIntPtr, out definingEntity, out isExplicit, out isInverse, out attrType, out domainEntity, out aggregationDefinition, out isOptional);
			name = marshalPtrToString(sdaiEXPRESSSTRING, nameIntPtr) ?? string.Empty;
		}

		/// <summary>
		///		engiGetAttrName                                         (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrName&lang=CS64)
		///
		///	This call can be used to get the name of the given attribute.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrName")]
		public static extern IntPtr engiGetAttrNamePtr(int_t attribute, int_t valueType, out IntPtr attributeName);

		public static string engiGetAttrName(int_t attribute, int_t valueType, out IntPtr attributeName)
		{
			IntPtr ptr = engiGetAttrNamePtr(attribute, valueType, out attributeName);
			return marshalPtrToString(sdaiEXPRESSSTRING, ptr) ?? string.Empty;
		}

		public static string engiGetAttrName(int_t attribute)
		{
			IntPtr attributeName = IntPtr.Zero;
			engiGetAttrName(attribute, sdaiSTRING, out attributeName);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(attributeName) ?? string.Empty;
		}

		/// <summary>
		///		engiGetAttrDefiningEntity                               (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrDefiningEntity&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrDefiningEntity")]
		public static extern int_t engiGetAttrDefiningEntity(int_t attribute);

		/// <summary>
		///		engiIsAttrExplicit                                      (https://rdf.bg/ifcdoc/index.html?topic=engiIsAttrExplicit&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiIsAttrExplicit")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiIsAttrExplicit(int_t attribute);

		/// <summary>
		///		engiIsAttrExplicitBN                                    (https://rdf.bg/ifcdoc/index.html?topic=engiIsAttrExplicitBN&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiIsAttrExplicitBN")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiIsAttrExplicitBN(int_t entity, string attributeName);

		[DllImport(libifcengine, EntryPoint = "engiIsAttrExplicitBN")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiIsAttrExplicitBN(int_t entity, byte[] attributeName);

		/// <summary>
		///		sdaiGetInstanceModel                                    (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetInstanceModel&lang=CS64)
		///
		///	Returns the model based on an instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetInstanceModel")]
		public static extern int_t sdaiGetInstanceModel(int_t instance);

		/// <summary>
		///		sdaiGetInstanceType                                     (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetInstanceType&lang=CS64)
		///
		///	Returns the entity based on an instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetInstanceType")]
		public static extern int_t sdaiGetInstanceType(int_t instance);

		/// <summary>
		///		sdaiGetMemberCount                                      (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetMemberCount&lang=CS64)
		///
		///	Returns the number of elements within an aggregation.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetMemberCount")]
		public static extern int_t sdaiGetMemberCount(int_t aggregate);

		/// <summary>
		///		sdaiIsKindOf                                            (https://rdf.bg/ifcdoc/index.html?topic=sdaiIsKindOf&lang=CS64)
		///
		///	This call checks if an instance is a type of a certain given entity.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiIsKindOf")]
		public static extern int_t sdaiIsKindOf(int_t instance, int_t entity);

		/// <summary>
		///		sdaiIsKindOfBN                                          (https://rdf.bg/ifcdoc/index.html?topic=sdaiIsKindOfBN&lang=CS64)
		///
		///	This call checks if an instance is a type of a certain given entity.
		///
		///	Technically sdaiIsKindOfBN will transform into the following call
		///		sdaiIsKindOf(
		///				instance,
		///				sdaiGetEntity(
		///						engiGetEntityModel(
		///								sdaiGetInstanceType(
		///										instance
		///									)
		///							),
		///						entityName
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiIsKindOfBN")]
		public static extern int_t sdaiIsKindOfBN(int_t instance, string entityName);

		[DllImport(libifcengine, EntryPoint = "sdaiIsKindOfBN")]
		public static extern int_t sdaiIsKindOfBN(int_t instance, byte[] entityName);

		/// <summary>
		///		engiGetAttrType                                         (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrType&lang=CS64)
		///
		///	Returns primitive SDAI data type for the attribute according to schema, e.g. sdaiINTEGER
		///
		///	In case of aggregation if will return base primitive type combined with engiTypeFlagAggr, e.g. sdaiINTEGER|engiTypeFlagAggr
		///
		///	For SELECT it will return sdaiINSTANCE if all options are instances or aggregation of instances, either sdaiADB
		///	In case of SELECT and sdaiINSTANCE, return value will be combined with engiTypeFlagAggrOption if some options are aggregation
		///	or engiTypeFlagAggr if all options are aggregations of instances
		///
		///	Comparing with engiGetExpressAttrType this function drills down into defined type to find base primitive type.
		///
		///	It works for explicit and inverse attributes
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrType")]
		public static extern int_t engiGetAttrType(int_t attribute);

		/// <summary>
		///		engiGetAttrTypeBN                                       (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrTypeBN&lang=CS64)
		///
		///	Combines sdaiGetAttrDefinition and engiGetAttrType.
		///
		///	Technically engiGetAttrTypeBN will transform into the following call
		///		engiGetAttrType(
		///				sdaiGetAttrDefinition(
		///						entity,
		///						attributeName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrTypeBN")]
		public static extern int_t engiGetAttrTypeBN(int_t entity, string attributeName);

		[DllImport(libifcengine, EntryPoint = "engiGetAttrTypeBN")]
		public static extern int_t engiGetAttrTypeBN(int_t entity, byte[] attributeName);

		/// <summary>
		///		engiGetExpressAttrType                                  (https://rdf.bg/ifcdoc/index.html?topic=engiGetExpressAttrType&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetExpressAttrType")]
		public static extern enum_express_data_type engiGetExpressAttrType(int_t attribute);

		/// <summary>
		///		engiGetAttrAggregation                                  (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrAggregation&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrAggregation")]
		public static extern int_t engiGetAttrAggregation(int_t attribute);

		/// <summary>
		///		engiGetInstanceAttrType                                 (https://rdf.bg/ifcdoc/index.html?topic=engiGetInstanceAttrType&lang=CS64)
		///
		///	Returns SDAI type for actual data stored in the instance for the attribute,
		///	compare with engiGetAttrType that returns type according to schema.
		///	It may be primitive type, sdaiAGGR or sdaiADB.
		///	Returns 0 for $ and *.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetInstanceAttrType")]
		public static extern int_t engiGetInstanceAttrType(int_t instance, int_t attribute);

		/// <summary>
		///		engiGetInstanceAttrTypeBN                               (https://rdf.bg/ifcdoc/index.html?topic=engiGetInstanceAttrTypeBN&lang=CS64)
		///
		///	Combines sdaiGetAttrDefinition and engiGetInstanceAttrType.
		///
		///	Technically engiGetInstanceAttrTypeBN will transform into the following call
		///		engiGetInstanceAttrType(
		///				instance,
		///				sdaiGetAttrDefinition(
		///						sdaiGetInstanceType(
		///								instance
		///							),
		///						attributeName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetInstanceAttrTypeBN")]
		public static extern int_t engiGetInstanceAttrTypeBN(int_t instance, string attributeName);

		[DllImport(libifcengine, EntryPoint = "engiGetInstanceAttrTypeBN")]
		public static extern int_t engiGetInstanceAttrTypeBN(int_t instance, byte[] attributeName);

		/// <summary>
		///		sdaiIsInstanceOf                                        (https://rdf.bg/ifcdoc/index.html?topic=sdaiIsInstanceOf&lang=CS64)
		///
		///	This call checks if an instance is an exact instance of a given entity.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiIsInstanceOf")]
		public static extern int_t sdaiIsInstanceOf(int_t instance, int_t entity);

		/// <summary>
		///		sdaiIsInstanceOfBN                                      (https://rdf.bg/ifcdoc/index.html?topic=sdaiIsInstanceOfBN&lang=CS64)
		///
		///	This call checks if an instance is an exact instance of a given entity.
		///
		///	Technically sdaiIsInstanceOfBN will transform into the following call
		///		sdaiIsInstanceOf(
		///				instance,
		///				sdaiGetEntity(
		///						engiGetEntityModel(
		///								sdaiGetInstanceType(
		///										instance
		///									)
		///							),
		///						entityName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiIsInstanceOfBN")]
		public static extern int_t sdaiIsInstanceOfBN(int_t instance, string entityName);

		[DllImport(libifcengine, EntryPoint = "sdaiIsInstanceOfBN")]
		public static extern int_t sdaiIsInstanceOfBN(int_t instance, byte[] entityName);

		/// <summary>
		///		sdaiIsEqual                                             (https://rdf.bg/ifcdoc/index.html?topic=sdaiIsEqual&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiIsEqual")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool sdaiIsEqual(int_t instanceI, int_t instanceII);

		/// <summary>
		///		sdaiValidateAttribute                                   (https://rdf.bg/ifcdoc/index.html?topic=sdaiValidateAttribute&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiValidateAttribute")]
		public static extern int_t sdaiValidateAttribute(int_t instance, int_t attribute);

		/// <summary>
		///		sdaiValidateAttributeBN                                 (https://rdf.bg/ifcdoc/index.html?topic=sdaiValidateAttributeBN&lang=CS64)
		///
		///	Technically it will transform into the following call
		///		sdaiValidateAttribute(
		///				instance,
		///				sdaiGetAttrDefinition(
		///						sdaiGetInstanceType(
		///								instance
		///							),
		///						attributeName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiValidateAttributeBN")]
		public static extern int_t sdaiValidateAttributeBN(int_t instance, string attributeName);

		[DllImport(libifcengine, EntryPoint = "sdaiValidateAttributeBN")]
		public static extern int_t sdaiValidateAttributeBN(int_t instance, byte[] attributeName);

		/// <summary>
		///		engiGetInstanceClassInfo                                (https://rdf.bg/ifcdoc/index.html?topic=engiGetInstanceClassInfo&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetInstanceClassInfo")]
		public static extern IntPtr engiGetInstanceClassInfo(int_t instance);

		/// <summary>
		///		engiGetInstanceClassInfoUC                              (https://rdf.bg/ifcdoc/index.html?topic=engiGetInstanceClassInfoUC&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetInstanceClassInfoUC")]
		public static extern IntPtr engiGetInstanceClassInfoUC(int_t instance);

		/// <summary>
		///		engiGetInstanceMetaInfo                                 (https://rdf.bg/ifcdoc/index.html?topic=engiGetInstanceMetaInfo&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetInstanceMetaInfo")]
		public static extern int_t engiGetInstanceMetaInfo(int_t instance, out int_t localId, out IntPtr entityName, out IntPtr entityNameUC);

		/// <summary>
		///		sdaiFindInstanceUsers                                   (https://rdf.bg/ifcdoc/index.html?topic=sdaiFindInstanceUsers&lang=CS64)
		///
		///	The function returns the identifiers of all the entity instances in the defined domain
		///	that reference the specified entity instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiFindInstanceUsers")]
		public static extern int_t sdaiFindInstanceUsers(int_t instance, int_t domain, int_t resultList);

		/// <summary>
		///		sdaiFindInstanceUsedIn                                  (https://rdf.bg/ifcdoc/index.html?topic=sdaiFindInstanceUsedIn&lang=CS64)
		///
		///	The function returns the identifiers of all the entity instances in the defined domain
		///	that reference the specified entity instance by the specified attribute (role).
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiFindInstanceUsedIn")]
		public static extern int_t sdaiFindInstanceUsedIn(int_t instance, int_t role, int_t domain, int_t resultList);

		/// <summary>
		///		sdaiFindInstanceUsedInBN                                (https://rdf.bg/ifcdoc/index.html?topic=sdaiFindInstanceUsedInBN&lang=CS64)
		///
		///	The function returns the identifiers of all the entity instances in the defined domain
		///	that reference the specified entity instance by the specified attribute (with roleName).
		///
		///	Technically sdaiFindInstanceUsedInBN will transform into the following call
		///		sdaiFindInstanceUsedIn(
		///				instance,
		///				sdaiGetAttrDefinition(
		///						sdaiGetInstanceType(
		///								instance
		///							),
		///						roleName
		///					),
		///				domain,
		///				resultList
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiFindInstanceUsedInBN")]
		public static extern int_t sdaiFindInstanceUsedInBN(int_t instance, string roleName, int_t domain, int_t resultList);

		[DllImport(libifcengine, EntryPoint = "sdaiFindInstanceUsedInBN")]
		public static extern int_t sdaiFindInstanceUsedInBN(int_t instance, byte[] roleName, int_t domain, int_t resultList);

		//
		//  Instance Writing API Calls
		//

		/// <summary>
		///		sdaiPrepend                                             (https://rdf.bg/ifcdoc/index.html?topic=sdaiPrepend&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to put
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiPrepend, and it works similarly for all put-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiPrepend but valid for all put-functions)
		///
		///	valueType				C/C++														C#
		///
		///	sdaiINTEGER				int_t val = 123;											int_t val = 123;
		///							sdaiPrepend (aggregate, sdaiINTEGER, &val);					IFCEngine.sdaiPrepend (aggregate, IFCEngine.sdaiINTEGER, ref val);
		///
		///	sdaiREAL or sdaiNUMBER	double val = 123.456;										double val = 123.456;
		///							sdaiPrepend (aggregate, sdaiREAL, &val);					IFCEngine.sdaiPrepend (aggregate, IFCEngine.sdaiREAL, ref val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val = sdaiTRUE;									bool val = true;
		///							sdaiPrepend (aggregate, sdaiBOOLEAN, &val);					IFCEngine.sdaiPrepend (aggregate, IFCEngine.sdaiBOOLEAN, ref val);
		///
		///	sdaiLOGICAL				const TCHAR* val = "U";										string val = "U";
		///							sdaiPrepend (aggregate, sdaiLOGICAL, val);					IFCEngine.sdaiPrepend (aggregate, IFCEngine.sdaiLOGICAL, val);
		///
		///	sdaiENUM				const TCHAR* val = "NOTDEFINED";							string val = "NOTDEFINED";
		///							sdaiPrepend (aggregate, sdaiENUM, val);						IFCEngine.sdaiPrepend (aggregate, IFCEngine.sdaiENUM, val);
		///
		///	sdaiBINARY				const TCHAR* val = "0123456ABC";							string val = "0123456ABC";
		///							sdaiPrepend (aggregate, sdaiBINARY, val);					IFCEngine.sdaiPrepend (aggregate, IFCEngine.sdaiBINARY, val);
		///
		///	sdaiSTRING				const char* val = "My Simple String";						string val = "My Simple String";
		///							sdaiPrepend (aggregate, sdaiSTRING, val);					IFCEngine.sdaiPrepend (aggregate, IFCEngine.sdaiSTRING, val);
		///
		///	sdaiUNICODE				const wchar_t* val = L"Any Unicode String";					string val = "Any Unicode String";
		///							sdaiPrepend (aggregate, sdaiUNICODE, val);					IFCEngine.sdaiPrepend (aggregate, IFCEngine.sdaiUNICODE, val);
		///
		///	sdaiEXPRESSSTRING		const char* val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";	string val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";
		///							sdaiPrepend (aggregate, sdaiEXPRESSSTRING, val);			IFCEngine.sdaiPrepend (aggregate, IFCEngine.sdaiEXPRESSSTRING, val);
		///
		///	sdaiINSTANCE			SdaiInstance val = sdaiCreateInstanceBN (model, "IFCSITE");	int_t val = IFCEngine.sdaiCreateInstanceBN (model, "IFCSITE");
		///							sdaiPrepend (aggregate, sdaiINSTANCE, val);					IFCEngine.sdaiPrepend (aggregate, IFCEngine.sdaiINSTANCE, val);
		///
		///	sdaiAGGR				SdaiAggr val = sdaiCreateAggr (inst, 0);					int_t val = sdaiCreateAggr (inst, 0);
		///							sdaiPutAttr (val, sdaiINSTANCE, inst);						IFCEngine.sdaiPutAttr (val, IFCEngine.sdaiINSTANCE, inst);
		///							sdaiPrepend (aggregate, sdaiAGGR, val);						IFCEngine.sdaiPrepend (aggregate, IFCEngine.sdaiAGGR, val);
		///
		///	sdaiADB					int_t integerValue = 123;									int_t integerValue = 123;	
		///							SdaiADB val = sdaiCreateADB (sdaiINTEGER, &integerValue);	int_t val = IFCEngine.sdaiCreateADB (IFCEngine.sdaiINTEGER, ref integerValue);
		///							sdaiPutADBTypePath (val, 1, "IFCINTEGER");					IFCEngine.sdaiPutADBTypePath (val, 1, "IFCINTEGER");
		///							sdaiPrepend (aggregate, sdaiADB, val);						IFCEngine.sdaiPrepend (aggregate, IFCEngine.sdaiADB, val);	
		///							...															...
		///							sdaiDeleteADB (val);	//	optional						IFCEngine.sdaiDeleteADB (val);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list		 $ (empty)
		///	sdaiINTEGER			Yes			 .			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			 .			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			 . 			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .			 .
		///	sdaiSTRING			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiUNICODE			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiEXPRESSSTRING	 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiPrepend")]
		public static extern void sdaiPrepend(int_t aggregate, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiPrepend")]
		public static extern void sdaiPrepend(int_t aggregate, int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiPrepend")]
		public static extern void sdaiPrepend(int_t aggregate, int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiPrepend")]
		public static extern void sdaiPrepend(int_t aggregate, int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiPrepend")]
		public static extern void sdaiPrepend(int_t aggregate, int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiPrepend")]
		public static extern void sdaiPrepend(int_t aggregate, int_t valueType, byte[] value);

		public static void sdaiPrepend(int_t aggregate, int_t valueType, string value)
		{
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				var bytes = stringToBytes(valueType, value);
				if (bytes != null)
				{
					sdaiPrepend(aggregate, valueType, bytes);
				}
			}
		}

		/// <summary>
		///		sdaiAppend                                              (https://rdf.bg/ifcdoc/index.html?topic=sdaiAppend&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to put
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiAppend, and it works similarly for all put-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiAppend but valid for all put-functions)
		///
		///	valueType				C/C++														C#
		///
		///	sdaiINTEGER				int_t val = 123;											int_t val = 123;
		///							sdaiAppend (aggregate, sdaiINTEGER, &val);					IFCEngine.sdaiAppend (aggregate, IFCEngine.sdaiINTEGER, ref val);
		///
		///	sdaiREAL or sdaiNUMBER	double val = 123.456;										double val = 123.456;
		///							sdaiAppend (aggregate, sdaiREAL, &val);						IFCEngine.sdaiAppend (aggregate, IFCEngine.sdaiREAL, ref val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val = sdaiTRUE;									bool val = true;
		///							sdaiAppend (aggregate, sdaiBOOLEAN, &val);					IFCEngine.sdaiAppend (aggregate, IFCEngine.sdaiBOOLEAN, ref val);
		///
		///	sdaiLOGICAL				const TCHAR* val = "U";										string val = "U";
		///							sdaiAppend (aggregate, sdaiLOGICAL, val);					IFCEngine.sdaiAppend (aggregate, IFCEngine.sdaiLOGICAL, val);
		///
		///	sdaiENUM				const TCHAR* val = "NOTDEFINED";							string val = "NOTDEFINED";
		///							sdaiAppend (aggregate, sdaiENUM, val);						IFCEngine.sdaiAppend (aggregate, IFCEngine.sdaiENUM, val);
		///
		///	sdaiBINARY				const TCHAR* val = "0123456ABC";							string val = "0123456ABC";
		///							sdaiAppend (aggregate, sdaiBINARY, val);					IFCEngine.sdaiAppend (aggregate, IFCEngine.sdaiBINARY, val);
		///
		///	sdaiSTRING				const char* val = "My Simple String";						string val = "My Simple String";
		///							sdaiAppend (aggregate, sdaiSTRING, val);					IFCEngine.sdaiAppend (aggregate, IFCEngine.sdaiSTRING, val);
		///
		///	sdaiUNICODE				const wchar_t* val = L"Any Unicode String";					string val = "Any Unicode String";
		///							sdaiAppend (aggregate, sdaiUNICODE, val);					IFCEngine.sdaiAppend (aggregate, IFCEngine.sdaiUNICODE, val);
		///
		///	sdaiEXPRESSSTRING		const char* val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";	string val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";
		///							sdaiAppend (aggregate, sdaiEXPRESSSTRING, val);				IFCEngine.sdaiAppend (aggregate, IFCEngine.sdaiEXPRESSSTRING, val);
		///
		///	sdaiINSTANCE			SdaiInstance val = sdaiCreateInstanceBN (model, "IFCSITE");	int_t val = IFCEngine.sdaiCreateInstanceBN (model, "IFCSITE");
		///							sdaiAppend (aggregate, sdaiINSTANCE, val);					IFCEngine.sdaiAppend (aggregate, IFCEngine.sdaiINSTANCE, val);
		///
		///	sdaiAGGR				SdaiAggr val = sdaiCreateAggr (inst, 0);					int_t val = sdaiCreateAggr (inst, 0);
		///							sdaiPutAttr (val, sdaiINSTANCE, inst);						IFCEngine.sdaiPutAttr (val, IFCEngine.sdaiINSTANCE, inst);
		///							sdaiAppend (aggregate, sdaiAGGR, val);						IFCEngine.sdaiAppend (aggregate, IFCEngine.sdaiAGGR, val);
		///
		///	sdaiADB					int_t integerValue = 123;									int_t integerValue = 123;	
		///							SdaiADB val = sdaiCreateADB (sdaiINTEGER, &integerValue);	int_t val = IFCEngine.sdaiCreateADB (IFCEngine.sdaiINTEGER, ref integerValue);
		///							sdaiPutADBTypePath (val, 1, "IFCINTEGER");					IFCEngine.sdaiPutADBTypePath (val, 1, "IFCINTEGER");
		///							sdaiAppend (aggregate, sdaiADB, val);						IFCEngine.sdaiAppend (aggregate, IFCEngine.sdaiADB, val);	
		///							...															...
		///							sdaiDeleteADB (val);	//	optional						IFCEngine.sdaiDeleteADB (val);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list		 $ (empty)
		///	sdaiINTEGER			Yes			 .			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			 .			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			 . 			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .			 .
		///	sdaiSTRING			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiUNICODE			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiEXPRESSSTRING	 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiAppend")]
		public static extern void sdaiAppend(int_t aggregate, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiAppend")]
		public static extern void sdaiAppend(int_t aggregate, int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiAppend")]
		public static extern void sdaiAppend(int_t aggregate, int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiAppend")]
		public static extern void sdaiAppend(int_t aggregate, int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiAppend")]
		public static extern void sdaiAppend(int_t aggregate, int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiAppend")]
		public static extern void sdaiAppend(int_t aggregate, int_t valueType, byte[] value);

		public static void sdaiAppend(int_t aggregate, int_t valueType, string value)
		{
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				var bytes = stringToBytes(valueType, value);
				if (bytes != null)
				{
					sdaiAppend(aggregate, valueType, bytes);
				}
			}
		}

		/// <summary>
		///		sdaiAdd                                                 (https://rdf.bg/ifcdoc/index.html?topic=sdaiAdd&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to put
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiAdd, and it works similarly for all put-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiAdd but valid for all put-functions)
		///
		///	valueType				C/C++														C#
		///
		///	sdaiINTEGER				int_t val = 123;											int_t val = 123;
		///							sdaiAdd (aggregate, sdaiINTEGER, &val);						IFCEngine.sdaiAdd (aggregate, IFCEngine.sdaiINTEGER, ref val);
		///
		///	sdaiREAL or sdaiNUMBER	double val = 123.456;										double val = 123.456;
		///							sdaiAdd (aggregate, sdaiREAL, &val);						IFCEngine.sdaiAdd (aggregate, IFCEngine.sdaiREAL, ref val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val = sdaiTRUE;									bool val = true;
		///							sdaiAdd (aggregate, sdaiBOOLEAN, &val);						IFCEngine.sdaiAdd (aggregate, IFCEngine.sdaiBOOLEAN, ref val);
		///
		///	sdaiLOGICAL				const TCHAR* val = "U";										string val = "U";
		///							sdaiAdd (aggregate, sdaiLOGICAL, val);						IFCEngine.sdaiAdd (aggregate, IFCEngine.sdaiLOGICAL, val);
		///
		///	sdaiENUM				const TCHAR* val = "NOTDEFINED";							string val = "NOTDEFINED";
		///							sdaiAdd (aggregate, sdaiENUM, val);							IFCEngine.sdaiAdd (aggregate, IFCEngine.sdaiENUM, val);
		///
		///	sdaiBINARY				const TCHAR* val = "0123456ABC";							string val = "0123456ABC";
		///							sdaiAdd (aggregate, sdaiBINARY, val);						IFCEngine.sdaiAdd (aggregate, IFCEngine.sdaiBINARY, val);
		///
		///	sdaiSTRING				const char* val = "My Simple String";						string val = "My Simple String";
		///							sdaiAdd (aggregate, sdaiSTRING, val);						IFCEngine.sdaiAdd (aggregate, IFCEngine.sdaiSTRING, val);
		///
		///	sdaiUNICODE				const wchar_t* val = L"Any Unicode String";					string val = "Any Unicode String";
		///							sdaiAdd (aggregate, sdaiUNICODE, val);						IFCEngine.sdaiAdd (aggregate, IFCEngine.sdaiUNICODE, val);
		///
		///	sdaiEXPRESSSTRING		const char* val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";	string val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";
		///							sdaiAdd (aggregate, sdaiEXPRESSSTRING, val);				IFCEngine.sdaiAdd (aggregate, IFCEngine.sdaiEXPRESSSTRING, val);
		///
		///	sdaiINSTANCE			SdaiInstance val = sdaiCreateInstanceBN (model, "IFCSITE");	int_t val = IFCEngine.sdaiCreateInstanceBN (model, "IFCSITE");
		///							sdaiAdd (aggregate, sdaiINSTANCE, val);						IFCEngine.sdaiAdd (aggregate, IFCEngine.sdaiINSTANCE, val);
		///
		///	sdaiAGGR				SdaiAggr val = sdaiCreateAggr (inst, 0);					int_t val = sdaiCreateAggr (inst, 0);
		///							sdaiPutAttr (val, sdaiINSTANCE, inst);						IFCEngine.sdaiPutAttr (val, IFCEngine.sdaiINSTANCE, inst);
		///							sdaiAdd (aggregate, sdaiAGGR, val);							IFCEngine.sdaiAdd (aggregate, IFCEngine.sdaiAGGR, val);
		///
		///	sdaiADB					int_t integerValue = 123;									int_t integerValue = 123;	
		///							SdaiADB val = sdaiCreateADB (sdaiINTEGER, &integerValue);	int_t val = IFCEngine.sdaiCreateADB (IFCEngine.sdaiINTEGER, ref integerValue);
		///							sdaiPutADBTypePath (val, 1, "IFCINTEGER");					IFCEngine.sdaiPutADBTypePath (val, 1, "IFCINTEGER");
		///							sdaiAdd (aggregate, sdaiADB, val);							IFCEngine.sdaiAdd (aggregate, IFCEngine.sdaiADB, val);	
		///							...															...
		///							sdaiDeleteADB (val);	//	optional						IFCEngine.sdaiDeleteADB (val);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list		 $ (empty)
		///	sdaiINTEGER			Yes			 .			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			 .			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			 . 			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .			 .
		///	sdaiSTRING			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiUNICODE			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiEXPRESSSTRING	 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiAdd")]
		public static extern void sdaiAdd(int_t aggregate, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiAdd")]
		public static extern void sdaiAdd(int_t aggregate, int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiAdd")]
		public static extern void sdaiAdd(int_t aggregate, int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiAdd")]
		public static extern void sdaiAdd(int_t aggregate, int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiAdd")]
		public static extern void sdaiAdd(int_t aggregate, int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiAdd")]
		public static extern void sdaiAdd(int_t aggregate, int_t valueType, byte[] value);

		public static void sdaiAdd(int_t aggregate, int_t valueType, string value)
		{
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				var bytes = stringToBytes(valueType, value);
				if (bytes != null)
				{
					sdaiAdd(aggregate, valueType, bytes);
				}
			}
		}

		/// <summary>
		///		sdaiInsertByIndex                                       (https://rdf.bg/ifcdoc/index.html?topic=sdaiInsertByIndex&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to put
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiInsertByIndex, and it works similarly for all put-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiInsertByIndex but valid for all put-functions)
		///
		///	valueType				C/C++															C#
		///
		///	sdaiINTEGER				int_t val = 123;												int_t val = 123;
		///							sdaiInsertByIndex (aggregate, index, sdaiINTEGER, &val);		IFCEngine.sdaiInsertByIndex (aggregate, index, IFCEngine.sdaiINTEGER, ref val);
		///
		///	sdaiREAL or sdaiNUMBER	double val = 123.456;											double val = 123.456;
		///							sdaiInsertByIndex (aggregate, index, sdaiREAL, &val);			IFCEngine.sdaiInsertByIndex (aggregate, index, IFCEngine.sdaiREAL, ref val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val = sdaiTRUE;										bool val = true;
		///							sdaiInsertByIndex (aggregate, index, sdaiBOOLEAN, &val);		IFCEngine.sdaiInsertByIndex (aggregate, index, IFCEngine.sdaiBOOLEAN, ref val);
		///
		///	sdaiLOGICAL				const TCHAR* val = "U";											string val = "U";
		///							sdaiInsertByIndex (aggregate, index, sdaiLOGICAL, val);			IFCEngine.sdaiInsertByIndex (aggregate, index, IFCEngine.sdaiLOGICAL, val);
		///
		///	sdaiENUM				const TCHAR* val = "NOTDEFINED";								string val = "NOTDEFINED";
		///							sdaiInsertByIndex (aggregate, index, sdaiENUM, val);			IFCEngine.sdaiInsertByIndex (aggregate, index, IFCEngine.sdaiENUM, val);
		///
		///	sdaiBINARY				const TCHAR* val = "0123456ABC";								string val = "0123456ABC";
		///							sdaiInsertByIndex (aggregate, index, sdaiBINARY, val);			IFCEngine.sdaiInsertByIndex (aggregate, index, IFCEngine.sdaiBINARY, val);
		///
		///	sdaiSTRING				const char* val = "My Simple String";							string val = "My Simple String";
		///							sdaiInsertByIndex (aggregate, index, sdaiSTRING, val);			IFCEngine.sdaiInsertByIndex (aggregate, index, IFCEngine.sdaiSTRING, val);
		///
		///	sdaiUNICODE				const wchar_t* val = L"Any Unicode String";						string val = "Any Unicode String";
		///							sdaiInsertByIndex (aggregate, index, sdaiUNICODE, val);			IFCEngine.sdaiInsertByIndex (aggregate, index, IFCEngine.sdaiUNICODE, val);
		///
		///	sdaiEXPRESSSTRING		const char* val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";		string val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";
		///							sdaiInsertByIndex (aggregate, index, sdaiEXPRESSSTRING, val);	IFCEngine.sdaiInsertByIndex (aggregate, index, IFCEngine.sdaiEXPRESSSTRING, val);
		///
		///	sdaiINSTANCE			SdaiInstance val = sdaiCreateInstanceBN (model, "IFCSITE");		int_t val = IFCEngine.sdaiCreateInstanceBN (model, "IFCSITE");
		///							sdaiInsertByIndex (aggregate, index, sdaiINSTANCE, val);		IFCEngine.sdaiInsertByIndex (aggregate, index, IFCEngine.sdaiINSTANCE, val);
		///
		///	sdaiAGGR				SdaiAggr val = sdaiCreateAggr (inst, 0);						int_t val = sdaiCreateAggr (inst, 0);
		///							sdaiPutAttr (val, sdaiINSTANCE, inst);							IFCEngine.sdaiPutAttr (val, IFCEngine.sdaiINSTANCE, inst);
		///							sdaiInsertByIndex (aggregate, index, sdaiAGGR, val);			IFCEngine.sdaiInsertByIndex (aggregate, index, IFCEngine.sdaiAGGR, val);
		///
		///	sdaiADB					int_t integerValue = 123;										int_t integerValue = 123;	
		///							SdaiADB val = sdaiCreateADB (sdaiINTEGER, &integerValue);		int_t val = IFCEngine.sdaiCreateADB (IFCEngine.sdaiINTEGER, ref integerValue);
		///							sdaiPutADBTypePath (val, 1, "IFCINTEGER");						IFCEngine.sdaiPutADBTypePath (val, 1, "IFCINTEGER");
		///							sdaiInsertByIndex (aggregate, index, sdaiADB, val);				IFCEngine.sdaiInsertByIndex (aggregate, index, IFCEngine.sdaiADB, val);	
		///							...																...
		///							sdaiDeleteADB (val);	//	optional							IFCEngine.sdaiDeleteADB (val);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list		 $ (empty)
		///	sdaiINTEGER			Yes			 .			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			 .			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			 . 			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .			 .
		///	sdaiSTRING			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiUNICODE			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiEXPRESSSTRING	 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiInsertByIndex")]
		public static extern void sdaiInsertByIndex(int_t aggregate, int_t index, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertByIndex")]
		public static extern void sdaiInsertByIndex(int_t aggregate, int_t index, int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertByIndex")]
		public static extern void sdaiInsertByIndex(int_t aggregate, int_t index, int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertByIndex")]
		public static extern void sdaiInsertByIndex(int_t aggregate, int_t index, int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertByIndex")]
		public static extern void sdaiInsertByIndex(int_t aggregate, int_t index, int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertByIndex")]
		public static extern void sdaiInsertByIndex(int_t aggregate, int_t index, int_t valueType, byte[] value);

		public static void sdaiInsertByIndex(int_t aggregate, int_t index, int_t valueType, string value)
		{
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				var bytes = stringToBytes(valueType, value);
				if (bytes != null)
				{
					sdaiInsertByIndex(aggregate, index, valueType, bytes);
				}
			}
		}

		/// <summary>
		///		sdaiInsertBefore                                        (https://rdf.bg/ifcdoc/index.html?topic=sdaiInsertBefore&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to put
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiInsertBefore, and it works similarly for all put-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiInsertBefore but valid for all put-functions)
		///
		///	valueType				C/C++														C#
		///
		///	sdaiINTEGER				int_t val = 123;											int_t val = 123;
		///							sdaiInsertBefore (iterator, sdaiINTEGER, &val);				IFCEngine.sdaiInsertBefore (iterator, IFCEngine.sdaiINTEGER, ref val);
		///
		///	sdaiREAL or sdaiNUMBER	double val = 123.456;										double val = 123.456;
		///							sdaiInsertBefore (iterator, sdaiREAL, &val);				IFCEngine.sdaiInsertBefore (iterator, IFCEngine.sdaiREAL, ref val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val = sdaiTRUE;									bool val = true;
		///							sdaiInsertBefore (iterator, sdaiBOOLEAN, &val);				IFCEngine.sdaiInsertBefore (iterator, IFCEngine.sdaiBOOLEAN, ref val);
		///
		///	sdaiLOGICAL				const TCHAR* val = "U";										string val = "U";
		///							sdaiInsertBefore (iterator, sdaiLOGICAL, val);				IFCEngine.sdaiInsertBefore (iterator, IFCEngine.sdaiLOGICAL, val);
		///
		///	sdaiENUM				const TCHAR* val = "NOTDEFINED";							string val = "NOTDEFINED";
		///							sdaiInsertBefore (iterator, sdaiENUM, val);					IFCEngine.sdaiInsertBefore (iterator, IFCEngine.sdaiENUM, val);
		///
		///	sdaiBINARY				const TCHAR* val = "0123456ABC";							string val = "0123456ABC";
		///							sdaiInsertBefore (iterator, sdaiBINARY, val);				IFCEngine.sdaiInsertBefore (iterator, IFCEngine.sdaiBINARY, val);
		///
		///	sdaiSTRING				const char* val = "My Simple String";						string val = "My Simple String";
		///							sdaiInsertBefore (iterator, sdaiSTRING, val);				IFCEngine.sdaiInsertBefore (iterator, IFCEngine.sdaiSTRING, val);
		///
		///	sdaiUNICODE				const wchar_t* val = L"Any Unicode String";					string val = "Any Unicode String";
		///							sdaiInsertBefore (iterator, sdaiUNICODE, val);				IFCEngine.sdaiInsertBefore (iterator, IFCEngine.sdaiUNICODE, val);
		///
		///	sdaiEXPRESSSTRING		const char* val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";	string val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";
		///							sdaiInsertBefore (iterator, sdaiEXPRESSSTRING, val);		IFCEngine.sdaiInsertBefore (iterator, IFCEngine.sdaiEXPRESSSTRING, val);
		///
		///	sdaiINSTANCE			SdaiInstance val = sdaiCreateInstanceBN (model, "IFCSITE");	int_t val = IFCEngine.sdaiCreateInstanceBN (model, "IFCSITE");
		///							sdaiInsertBefore (iterator, sdaiINSTANCE, val);				IFCEngine.sdaiInsertBefore (iterator, IFCEngine.sdaiINSTANCE, val);
		///
		///	sdaiAGGR				SdaiAggr val = sdaiCreateAggr (inst, 0);					int_t val = sdaiCreateAggr (inst, 0);
		///							sdaiPutAttr (val, sdaiINSTANCE, inst);						IFCEngine.sdaiPutAttr (val, IFCEngine.sdaiINSTANCE, inst);
		///							sdaiInsertBefore (iterator, sdaiAGGR, val);					IFCEngine.sdaiInsertBefore (iterator, IFCEngine.sdaiAGGR, val);
		///
		///	sdaiADB					int_t integerValue = 123;									int_t integerValue = 123;	
		///							SdaiADB val = sdaiCreateADB (sdaiINTEGER, &integerValue);	int_t val = IFCEngine.sdaiCreateADB (IFCEngine.sdaiINTEGER, ref integerValue);
		///							sdaiPutADBTypePath (val, 1, "IFCINTEGER");					IFCEngine.sdaiPutADBTypePath (val, 1, "IFCINTEGER");
		///							sdaiInsertBefore (iterator, sdaiADB, val);					IFCEngine.sdaiInsertBefore (iterator, IFCEngine.sdaiADB, val);	
		///							...															...
		///							sdaiDeleteADB (val);	//	optional						IFCEngine.sdaiDeleteADB (val);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list		 $ (empty)
		///	sdaiINTEGER			Yes			 .			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			 .			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			 . 			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .			 .
		///	sdaiSTRING			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiUNICODE			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiEXPRESSSTRING	 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiInsertBefore")]
		public static extern void sdaiInsertBefore(int_t iterator, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertBefore")]
		public static extern void sdaiInsertBefore(int_t iterator, int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertBefore")]
		public static extern void sdaiInsertBefore(int_t iterator, int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertBefore")]
		public static extern void sdaiInsertBefore(int_t iterator, int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertBefore")]
		public static extern void sdaiInsertBefore(int_t iterator, int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertBefore")]
		public static extern void sdaiInsertBefore(int_t iterator, int_t valueType, byte[] value);

		public static void sdaiInsertBefore(int_t iterator, int_t valueType, string value)
		{
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				var bytes = stringToBytes(valueType, value);
				if (bytes != null)
				{
					sdaiInsertBefore(iterator, valueType, bytes);
				}
			}
		}

		/// <summary>
		///		sdaiInsertAfter                                         (https://rdf.bg/ifcdoc/index.html?topic=sdaiInsertAfter&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to put
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiInsertAfter, and it works similarly for all put-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiInsertAfter but valid for all put-functions)
		///
		///	valueType				C/C++														C#
		///
		///	sdaiINTEGER				int_t val = 123;											int_t val = 123;
		///							sdaiInsertAfter (iterator, sdaiINTEGER, &val);				IFCEngine.sdaiInsertAfter (iterator, IFCEngine.sdaiINTEGER, ref val);
		///
		///	sdaiREAL or sdaiNUMBER	double val = 123.456;										double val = 123.456;
		///							sdaiInsertAfter (iterator, sdaiREAL, &val);					IFCEngine.sdaiInsertAfter (iterator, IFCEngine.sdaiREAL, ref val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val = sdaiTRUE;									bool val = true;
		///							sdaiInsertAfter (iterator, sdaiBOOLEAN, &val);				IFCEngine.sdaiInsertAfter (iterator, IFCEngine.sdaiBOOLEAN, ref val);
		///
		///	sdaiLOGICAL				const TCHAR* val = "U";										string val = "U";
		///							sdaiInsertAfter (iterator, sdaiLOGICAL, val);				IFCEngine.sdaiInsertAfter (iterator, IFCEngine.sdaiLOGICAL, val);
		///
		///	sdaiENUM				const TCHAR* val = "NOTDEFINED";							string val = "NOTDEFINED";
		///							sdaiInsertAfter (iterator, sdaiENUM, val);					IFCEngine.sdaiInsertAfter (iterator, IFCEngine.sdaiENUM, val);
		///
		///	sdaiBINARY				const TCHAR* val = "0123456ABC";							string val = "0123456ABC";
		///							sdaiInsertAfter (iterator, sdaiBINARY, val);				IFCEngine.sdaiInsertAfter (iterator, IFCEngine.sdaiBINARY, val);
		///
		///	sdaiSTRING				const char* val = "My Simple String";						string val = "My Simple String";
		///							sdaiInsertAfter (iterator, sdaiSTRING, val);				IFCEngine.sdaiInsertAfter (iterator, IFCEngine.sdaiSTRING, val);
		///
		///	sdaiUNICODE				const wchar_t* val = L"Any Unicode String";					string val = "Any Unicode String";
		///							sdaiInsertAfter (iterator, sdaiUNICODE, val);				IFCEngine.sdaiInsertAfter (iterator, IFCEngine.sdaiUNICODE, val);
		///
		///	sdaiEXPRESSSTRING		const char* val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";	string val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";
		///							sdaiInsertAfter (iterator, sdaiEXPRESSSTRING, val);			IFCEngine.sdaiInsertAfter (iterator, IFCEngine.sdaiEXPRESSSTRING, val);
		///
		///	sdaiINSTANCE			SdaiInstance val = sdaiCreateInstanceBN (model, "IFCSITE");	int_t val = IFCEngine.sdaiCreateInstanceBN (model, "IFCSITE");
		///							sdaiInsertAfter (iterator, sdaiINSTANCE, val);				IFCEngine.sdaiInsertAfter (iterator, IFCEngine.sdaiINSTANCE, val);
		///
		///	sdaiAGGR				SdaiAggr val = sdaiCreateAggr (inst, 0);					int_t val = sdaiCreateAggr (inst, 0);
		///							sdaiPutAttr (val, sdaiINSTANCE, inst);						IFCEngine.sdaiPutAttr (val, IFCEngine.sdaiINSTANCE, inst);
		///							sdaiInsertAfter (iterator, sdaiAGGR, val);					IFCEngine.sdaiInsertAfter (iterator, IFCEngine.sdaiAGGR, val);
		///
		///	sdaiADB					int_t integerValue = 123;									int_t integerValue = 123;	
		///							SdaiADB val = sdaiCreateADB (sdaiINTEGER, &integerValue);	int_t val = IFCEngine.sdaiCreateADB (IFCEngine.sdaiINTEGER, ref integerValue);
		///							sdaiPutADBTypePath (val, 1, "IFCINTEGER");					IFCEngine.sdaiPutADBTypePath (val, 1, "IFCINTEGER");
		///							sdaiInsertAfter (iterator, sdaiADB, val);					IFCEngine.sdaiInsertAfter (iterator, IFCEngine.sdaiADB, val);	
		///							...															...
		///							sdaiDeleteADB (val);	//	optional						IFCEngine.sdaiDeleteADB (val);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list		 $ (empty)
		///	sdaiINTEGER			Yes			 .			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			 .			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			 . 			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .			 .
		///	sdaiSTRING			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiUNICODE			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiEXPRESSSTRING	 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiInsertAfter")]
		public static extern void sdaiInsertAfter(int_t iterator, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertAfter")]
		public static extern void sdaiInsertAfter(int_t iterator, int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertAfter")]
		public static extern void sdaiInsertAfter(int_t iterator, int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertAfter")]
		public static extern void sdaiInsertAfter(int_t iterator, int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertAfter")]
		public static extern void sdaiInsertAfter(int_t iterator, int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiInsertAfter")]
		public static extern void sdaiInsertAfter(int_t iterator, int_t valueType, byte[] value);

		public static void sdaiInsertAfter(int_t iterator, int_t valueType, string value)
		{
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				var bytes = stringToBytes(valueType, value);
				if (bytes != null)
				{
					sdaiInsertAfter(iterator, valueType, bytes);
				}
			}
		}

		/// <summary>
		///		sdaiCreateADB                                           (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateADB&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to put
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiCreateADB, and it works similarly for all put-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiCreateADB but valid for all put-functions)
		///
		///	valueType				C/C++														C#
		///
		///	sdaiINTEGER				int_t val = 123;											int_t val = 123;
		///							SdaiADB adb = sdaiCreateADB (sdaiINTEGER, &val);			int_t adb = IFCEngine.sdaiCreateADB (IFCEngine.sdaiINTEGER, ref val);
		///
		///	sdaiREAL or sdaiNUMBER	double val = 123.456;										double val = 123.456;
		///							SdaiADB adb = sdaiCreateADB (sdaiREAL, &val);				int_t adb = IFCEngine.sdaiCreateADB (IFCEngine.sdaiREAL, ref val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val = sdaiTRUE;									bool val = true;
		///							SdaiADB adb = sdaiCreateADB (sdaiBOOLEAN, &val);			int_t adb = IFCEngine.sdaiCreateADB (IFCEngine.sdaiBOOLEAN, ref val);
		///
		///	sdaiLOGICAL				const TCHAR* val = "U";										string val = "U";
		///							SdaiADB adb = sdaiCreateADB (sdaiLOGICAL, val);				int_t adb = IFCEngine.sdaiCreateADB (IFCEngine.sdaiLOGICAL, val);
		///
		///	sdaiENUM				const TCHAR* val = "NOTDEFINED";							string val = "NOTDEFINED";
		///							SdaiADB adb = sdaiCreateADB (sdaiENUM, val);				int_t adb = IFCEngine.sdaiCreateADB (IFCEngine.sdaiENUM, val);
		///
		///	sdaiBINARY				const TCHAR* val = "0123456ABC";							string val = "0123456ABC";
		///							SdaiADB adb = sdaiCreateADB (sdaiBINARY, val);				int_t adb = IFCEngine.sdaiCreateADB (IFCEngine.sdaiBINARY, val);
		///
		///	sdaiSTRING				const char* val = "My Simple String";						string val = "My Simple String";
		///							SdaiADB adb = sdaiCreateADB (sdaiSTRING, val);				int_t adb = IFCEngine.sdaiCreateADB (IFCEngine.sdaiSTRING, val);
		///
		///	sdaiUNICODE				const wchar_t* val = L"Any Unicode String";					string val = "Any Unicode String";
		///							SdaiADB adb = sdaiCreateADB (sdaiUNICODE, val);				int_t adb = IFCEngine.sdaiCreateADB (IFCEngine.sdaiUNICODE, val);
		///
		///	sdaiEXPRESSSTRING		const char* val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";	string val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";
		///							SdaiADB adb = sdaiCreateADB (sdaiEXPRESSSTRING, val);		int_t adb = IFCEngine.sdaiCreateADB (IFCEngine.sdaiEXPRESSSTRING, val);
		///
		///	sdaiINSTANCE			SdaiInstance val = sdaiCreateInstanceBN (model, "IFCSITE");	int_t val = IFCEngine.sdaiCreateInstanceBN (model, "IFCSITE");
		///							SdaiADB adb = sdaiCreateADB (sdaiINSTANCE, val);			int_t adb = IFCEngine.sdaiCreateADB (IFCEngine.sdaiINSTANCE, val);
		///
		///	sdaiAGGR				SdaiAggr val = sdaiCreateAggr (inst, 0);					int_t val = sdaiCreateAggr (inst, 0);
		///							sdaiPutAttr (val, sdaiINSTANCE, inst);						IFCEngine.sdaiPutAttr (val, IFCEngine.sdaiINSTANCE, inst);
		///							SdaiADB adb = sdaiCreateADB (sdaiAGGR, val);				int_t adb = IFCEngine.sdaiCreateADB (IFCEngine.sdaiAGGR, val);
		///
		///	sdaiADB					not applicable
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list		 $ (empty)
		///	sdaiINTEGER			Yes			 .			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			 .			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			 . 			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .			 .
		///	sdaiSTRING			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiUNICODE			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiEXPRESSSTRING	 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateADB")]
		public static extern int_t sdaiCreateADB(int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiCreateADB")]
		public static extern int_t sdaiCreateADB(int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiCreateADB")]
		public static extern int_t sdaiCreateADB(int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiCreateADB")]
		public static extern int_t sdaiCreateADB(int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiCreateADB")]
		public static extern int_t sdaiCreateADB(int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiCreateADB")]
		public static extern int_t sdaiCreateADB(int_t valueType, byte[] value);

		public static int_t sdaiCreateADB(int_t valueType, string value)
		{
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				var bytes = stringToBytes(valueType, value);
				if (bytes != null)
				{
					return sdaiCreateADB(valueType, bytes);
				}
			}
			return 0;
		}

		/// <summary>
		///		sdaiCreateAggr                                          (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateAggr&lang=CS64)
		///
		///	This call creates an aggregation.
		///	The instance has to be present,
		///	the attribute argument can be empty (0) in case the aggregation is an nested aggregation for this specific instance,
		///	preferred use would be use of sdaiCreateNestedAggr in such a case.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateAggr")]
		public static extern int_t sdaiCreateAggr(int_t instance, int_t attribute);

		/// <summary>
		///		sdaiCreateAggrBN                                        (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateAggrBN&lang=CS64)
		///
		///	This call creates an aggregation.
		///	The instance has to be present,
		///	the attributeName argument can be NULL (0) in case the aggregation is an nested aggregation for this specific instance,
		///	preferred use would be use of sdaiCreateNestedAggr in such a case.
		///
		///	Technically sdaiCreateAggrBN will transform into the following call
		///		(attributeName) ?
		///			sdaiCreateAggr(
		///					instance,
		///					sdaiGetAttrDefinition(
		///							sdaiGetInstanceType(
		///									instance
		///								),
		///							attributeName
		///						)
		///				) :
		///			sdaiCreateAggr(
		///					instance,
		///					nullptr
		///				);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateAggrBN")]
		public static extern int_t sdaiCreateAggrBN(int_t instance, string attributeName);

		[DllImport(libifcengine, EntryPoint = "sdaiCreateAggrBN")]
		public static extern int_t sdaiCreateAggrBN(int_t instance, byte[] attributeName);

		/// <summary>
		///		sdaiCreateNPL                                           (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateNPL&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateNPL")]
		public static extern int_t sdaiCreateNPL();

		/// <summary>
		///		sdaiDeleteNPL                                           (https://rdf.bg/ifcdoc/index.html?topic=sdaiDeleteNPL&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiDeleteNPL")]
		public static extern void sdaiDeleteNPL(int_t list);

		/// <summary>
		///		sdaiCreateNestedAggr                                    (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateNestedAggr&lang=CS64)
		///
		///	This call creates an aggregation within an aggregation.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateNestedAggr")]
		public static extern int_t sdaiCreateNestedAggr(int_t aggregate);

		/// <summary>
		///		sdaiCreateNestedAggrByIndex                             (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateNestedAggrByIndex&lang=CS64)
		///
		///	The function creates an aggregate instance and replaces the existing member of the specified ordered aggregate instance
		///	referenced by the specified index.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateNestedAggrByIndex")]
		public static extern int_t sdaiCreateNestedAggrByIndex(int_t aggregate, int_t index);

		/// <summary>
		///		sdaiInsertNestedAggrByIndex                             (https://rdf.bg/ifcdoc/index.html?topic=sdaiInsertNestedAggrByIndex&lang=CS64)
		///
		///	The function creates an aggregate instance as a member of the specified ordered aggregate instance.
		///	The newly created aggregate is inserted into the aggregate at the position referenced by the specified index.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiInsertNestedAggrByIndex")]
		public static extern int_t sdaiInsertNestedAggrByIndex(int_t aggregate, int_t index);

		/// <summary>
		///		sdaiCreateNestedAggrByItr                               (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateNestedAggrByItr&lang=CS64)
		///
		///	The function creates an aggregate instance replacing the current member of the aggregate instance
		///	referenced by the specified iterator.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateNestedAggrByItr")]
		public static extern int_t sdaiCreateNestedAggrByItr(int_t iterator);

		/// <summary>
		///		sdaiInsertNestedAggrBefore                              (https://rdf.bg/ifcdoc/index.html?topic=sdaiInsertNestedAggrBefore&lang=CS64)
		///
		///	The function creates an aggregate instance as a member of a list instance.
		///	The newly created aggregate is inserted into the list instance before the member referenced by the specified iterator.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiInsertNestedAggrBefore")]
		public static extern int_t sdaiInsertNestedAggrBefore(int_t iterator);

		/// <summary>
		///		sdaiInsertNestedAggrAfter                               (https://rdf.bg/ifcdoc/index.html?topic=sdaiInsertNestedAggrAfter&lang=CS64)
		///
		///	The function creates an aggregate instance as a member of a list instance.
		///	The newly created aggregate is inserted into the list instance after the member referenced by the specified iterator.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiInsertNestedAggrAfter")]
		public static extern int_t sdaiInsertNestedAggrAfter(int_t iterator);

		/// <summary>
		///		sdaiCreateNestedAggrADB                                 (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateNestedAggrADB&lang=CS64)
		///
		///	The CreateNestedAggrABD function creates an aggregate instance as a member of (an unordered)
		///	aggregate instance in the case where the type of the aggregate to create is a SELECT TYPE and
		///	ambiguous.
		///	Input ADB is expected to have type path.
		///	The function sets the value of the ADB with the identifier of the newly created aggregate instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateNestedAggrADB")]
		public static extern int_t sdaiCreateNestedAggrADB(int_t aggregate, int_t selaggrInstance);

		/// <summary>
		///		sdaiCreateNestedAggrByIndexADB                          (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateNestedAggrByIndexADB&lang=CS64)
		///
		///	The function creates an aggregate instance and replaces the existing member of the specified ordered aggregate instance 
		///	referenced by the specified index.
		///	Input ADB is expected to have type path.
		///	The function sets the value of the ADB with the identifier of the newly created aggregate instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateNestedAggrByIndexADB")]
		public static extern int_t sdaiCreateNestedAggrByIndexADB(int_t aggregate, int_t index, int_t selaggrInstance);

		/// <summary>
		///		sdaiInsertNestedAggrByIndexADB                          (https://rdf.bg/ifcdoc/index.html?topic=sdaiInsertNestedAggrByIndexADB&lang=CS64)
		///
		///	The function creates an aggregate instance as member of the specified ordered aggregate instance. 
		///	The newly created aggregate is inserted into the aggregate at the position referenced by the specified index.
		///	Input ADB is expected to have type path.
		///	The function sets the value of the ADB with the identifier of the newly created aggregate instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiInsertNestedAggrByIndexADB")]
		public static extern int_t sdaiInsertNestedAggrByIndexADB(int_t aggregate, int_t index, int_t selaggrInstance);

		/// <summary>
		///		sdaiCreateNestedAggrByItrADB                            (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateNestedAggrByItrADB&lang=CS64)
		///
		///	The function creates an aggregate instance replacing the current member of the aggregate instance 
		///	referenced by the specified iterator where the type of the aggregate to create is a SELECT TYPE and ambiguous,
		///	Input ADB is expected to have type path.
		///	The function sets the value of the ADB with the identifier of the newly created aggregate instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateNestedAggrByItrADB")]
		public static extern int_t sdaiCreateNestedAggrByItrADB(int_t iterator, int_t selaggrInstance);

		/// <summary>
		///		sdaiInsertNestedAggrBeforeADB                           (https://rdf.bg/ifcdoc/index.html?topic=sdaiInsertNestedAggrBeforeADB&lang=CS64)
		///
		///	The function creates an aggregate instance as a member of a list instance where the type of the aggregate to create is a SELECT TYPE and ambiguous.
		///	The newly created aggregate is inserted into the list instance before the member referenced by the specified iterator.
		///	Input ADB is expected to have type path.
		///	The function sets the value of the ADB with the identifier of the newly created aggregate instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiInsertNestedAggrBeforeADB")]
		public static extern int_t sdaiInsertNestedAggrBeforeADB(int_t iterator, int_t selaggrInstance);

		/// <summary>
		///		sdaiInsertNestedAggrAfterADB                            (https://rdf.bg/ifcdoc/index.html?topic=sdaiInsertNestedAggrAfterADB&lang=CS64)
		///
		///	The function creates an aggregate instance as a member of a list instance where the type of the aggregate to create is a SELECT TYPE and ambiguous.
		///	The newly created aggregate is inserted into the list instance after the member referenced by the specified iterator.
		///	Input ADB is expected to have type path.
		///	The function sets the value of the ADB with the identifier of the newly created aggregate instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiInsertNestedAggrAfterADB")]
		public static extern int_t sdaiInsertNestedAggrAfterADB(int_t iterator, int_t selaggrInstance);

		/// <summary>
		///		sdaiRemoveByIndex                                       (https://rdf.bg/ifcdoc/index.html?topic=sdaiRemoveByIndex&lang=CS64)
		///
		///	The function removes the member of the specified list referenced by the specified index.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiRemoveByIndex")]
		public static extern void sdaiRemoveByIndex(int_t aggregate, int_t index);

		/// <summary>
		///		sdaiRemoveByIterator                                    (https://rdf.bg/ifcdoc/index.html?topic=sdaiRemoveByIterator&lang=CS64)
		///
		///	The function removes the current member of an aggregate instance, that is not an array, referenced by the specified iterator.
		///	After executing the function, the iterator position set as if the sdaiNext function had been invoked before the member was removed.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiRemoveByIterator")]
		public static extern void sdaiRemoveByIterator(int_t iterator);

		/// <summary>
		///		sdaiRemove                                              (https://rdf.bg/ifcdoc/index.html?topic=sdaiRemove&lang=CS64)
		///
		///	The function removes one occurrence of the specified value from the specified unordered aggregate instance.
		///
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiRemove, and it works similarly for all put-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiRemove but valid for all put-functions)
		///
		///	valueType				C/C++														C#
		///
		///	sdaiINTEGER				int_t val = 123;											int_t val = 123;
		///							sdaiRemove (aggregate, sdaiINTEGER, &val);					IFCEngine.sdaiRemove (aggregate, IFCEngine.sdaiINTEGER, ref val);
		///
		///	sdaiREAL or sdaiNUMBER	double val = 123.456;										double val = 123.456;
		///							sdaiRemove (aggregate, sdaiREAL, &val);						IFCEngine.sdaiRemove (aggregate, IFCEngine.sdaiREAL, ref val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val = sdaiTRUE;									bool val = true;
		///							sdaiRemove (aggregate, sdaiBOOLEAN, &val);					IFCEngine.sdaiRemove (aggregate, IFCEngine.sdaiBOOLEAN, ref val);
		///
		///	sdaiLOGICAL				const TCHAR* val = "U";										string val = "U";
		///							sdaiRemove (aggregate, sdaiLOGICAL, val);					IFCEngine.sdaiRemove (aggregate, IFCEngine.sdaiLOGICAL, val);
		///
		///	sdaiENUM				const TCHAR* val = "NOTDEFINED";							string val = "NOTDEFINED";
		///							sdaiRemove (aggregate, sdaiENUM, val);						IFCEngine.sdaiRemove (aggregate, IFCEngine.sdaiENUM, val);
		///
		///	sdaiBINARY				const TCHAR* val = "0123456ABC";							string val = "0123456ABC";
		///							sdaiRemove (aggregate, sdaiBINARY, val);					IFCEngine.sdaiRemove (aggregate, IFCEngine.sdaiBINARY, val);
		///
		///	sdaiSTRING				const char* val = "My Simple String";						string val = "My Simple String";
		///							sdaiRemove (aggregate, sdaiSTRING, val);					IFCEngine.sdaiRemove (aggregate, IFCEngine.sdaiSTRING, val);
		///
		///	sdaiUNICODE				const wchar_t* val = L"Any Unicode String";					string val = "Any Unicode String";
		///							sdaiRemove (aggregate, sdaiUNICODE, val);					IFCEngine.sdaiRemove (aggregate, IFCEngine.sdaiUNICODE, val);
		///
		///	sdaiEXPRESSSTRING		const char* val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";	string val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";
		///							sdaiRemove (aggregate, sdaiEXPRESSSTRING, val);				IFCEngine.sdaiRemove (aggregate, IFCEngine.sdaiEXPRESSSTRING, val);
		///
		///	sdaiINSTANCE			SdaiInstance val = ...										int_t val = ...
		///							sdaiRemove (aggregate, sdaiINSTANCE, val);					IFCEngine.sdaiRemove (aggregate, IFCEngine.sdaiINSTANCE, val);
		///
		///	sdaiAGGR				SdaiAggr val = ...											int_t val = ...
		///							sdaiRemove (aggregate, sdaiAGGR, val);						IFCEngine.sdaiRemove (aggregate, IFCEngine.sdaiAGGR, val);
		///
		///	sdaiADB					SdaiADB val = ...											int_t val = ...
		///							sdaiRemove (aggregate, sdaiADB, val);						IFCEngine.sdaiRemove (aggregate, IFCEngine.sdaiADB, val);
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list		 $ (empty)
		///	sdaiINTEGER			Yes			 .			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			 .			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			 . 			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .			 .
		///	sdaiSTRING			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiUNICODE			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiEXPRESSSTRING	 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiRemove")]
		public static extern void sdaiRemove(int_t aggregate, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiRemove")]
		public static extern void sdaiRemove(int_t aggregate, int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiRemove")]
		public static extern void sdaiRemove(int_t aggregate, int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiRemove")]
		public static extern void sdaiRemove(int_t aggregate, int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiRemove")]
		public static extern void sdaiRemove(int_t aggregate, int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiRemove")]
		public static extern void sdaiRemove(int_t aggregate, int_t valueType, byte[] value);

		public static void sdaiRemove(int_t aggregate, int_t valueType, string value)
		{
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				var bytes = stringToBytes(valueType, value);
				if (bytes != null)
				{
					sdaiRemove(aggregate, valueType, bytes);
				}
			}
		}

		/// <summary>
		///		sdaiTestArrayByIndex                                    (https://rdf.bg/ifcdoc/index.html?topic=sdaiTestArrayByIndex&lang=CS64)
		///
		///	The function tests whether the member of the specified array referenced by the specified index position has a value.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiTestArrayByIndex")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool sdaiTestArrayByIndex(int_t aggregate, int_t index);

		/// <summary>
		///		sdaiTestArrayByItr                                      (https://rdf.bg/ifcdoc/index.html?topic=sdaiTestArrayByItr&lang=CS64)
		///
		///	The function tests whether the member of the specified array referenced by the specified index position has a value.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiTestArrayByItr")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool sdaiTestArrayByItr(int_t iterator);

		/// <summary>
		///		sdaiCreateInstance                                      (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateInstance&lang=CS64)
		///
		///	This call creates an instance of the given entity.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateInstance")]
		public static extern int_t sdaiCreateInstance(int_t model, int_t entity);

		/// <summary>
		///		sdaiCreateInstanceBN                                    (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateInstanceBN&lang=CS64)
		///
		///	This call creates an instance of the given entity.
		///
		///	Technically it will transform into the following call
		///		sdaiCreateInstance(
		///				model,
		///				sdaiGetEntity(
		///						model,
		///						entityName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateInstanceBN")]
		public static extern int_t sdaiCreateInstanceBN(int_t model, string entityName);

		[DllImport(libifcengine, EntryPoint = "sdaiCreateInstanceBN")]
		public static extern int_t sdaiCreateInstanceBN(int_t model, byte[] entityName);

		/// <summary>
		///		sdaiCreateComplexInstance                               (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateComplexInstance&lang=CS64)
		///
		///	This call creates a new application instance of the specified type, as determined by a constructed entity type
		///	that is made up of the supplied simple entity types, in the specified SDAI model.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateComplexInstance")]
		public static extern int_t sdaiCreateComplexInstance(int_t model, int_t entityList);

		/// <summary>
		///		sdaiCreateComplexInstanceBN                             (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateComplexInstanceBN&lang=CS64)
		///
		///	This call creates a new application instance of the specified type, as determined by a constructed entity type
		///	that is made up of the supplied simple entity types, in the specified SDAI model.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateComplexInstanceBN")]
		public static extern int_t sdaiCreateComplexInstanceBN(int_t model, int_t nameNumber, out IntPtr nameVector);

		/// <summary>
		///		sdaiDeleteInstance                                      (https://rdf.bg/ifcdoc/index.html?topic=sdaiDeleteInstance&lang=CS64)
		///
		///	This call will delete an existing instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiDeleteInstance")]
		public static extern void sdaiDeleteInstance(int_t instance);

		/// <summary>
		///		sdaiPutADBTypePath                                      (https://rdf.bg/ifcdoc/index.html?topic=sdaiPutADBTypePath&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiPutADBTypePath")]
		public static extern void sdaiPutADBTypePath(int_t ADB, int_t pathCount, string path);

		[DllImport(libifcengine, EntryPoint = "sdaiPutADBTypePath")]
		public static extern void sdaiPutADBTypePath(int_t ADB, int_t pathCount, byte[] path);

		/// <summary>
		///		sdaiPutAttr                                             (https://rdf.bg/ifcdoc/index.html?topic=sdaiPutAttr&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to put
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiPutAttr, and it works similarly for all put-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiPutAttr but valid for all put-functions)
		///
		///	valueType				C/C++														C#
		///
		///	sdaiINTEGER				int_t val = 123;											int_t val = 123;
		///							sdaiPutAttr (instance, attribute, sdaiINTEGER, &val);		IFCEngine.sdaiPutAttr (instance, attribute, IFCEngine.sdaiINTEGER, ref val);
		///
		///	sdaiREAL or sdaiNUMBER	double val = 123.456;										double val = 123.456;
		///							sdaiPutAttr (instance, attribute, sdaiREAL, &val);			IFCEngine.sdaiPutAttr (instance, attribute, IFCEngine.sdaiREAL, ref val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val = sdaiTRUE;									bool val = true;
		///							sdaiPutAttr (instance, attribute, sdaiBOOLEAN, &val);		IFCEngine.sdaiPutAttr (instance, attribute, IFCEngine.sdaiBOOLEAN, ref val);
		///
		///	sdaiLOGICAL				const TCHAR* val = "U";										string val = "U";
		///							sdaiPutAttr (instance, attribute, sdaiLOGICAL, val);		IFCEngine.sdaiPutAttr (instance, attribute, IFCEngine.sdaiLOGICAL, val);
		///
		///	sdaiENUM				const TCHAR* val = "NOTDEFINED";							string val = "NOTDEFINED";
		///							sdaiPutAttr (instance, attribute, sdaiENUM, val);			IFCEngine.sdaiPutAttr (instance, attribute, IFCEngine.sdaiENUM, val);
		///
		///	sdaiBINARY				const TCHAR* val = "0123456ABC";							string val = "0123456ABC";
		///							sdaiPutAttr (instance, attribute, sdaiBINARY, val);			IFCEngine.sdaiPutAttr (instance, attribute, IFCEngine.sdaiBINARY, val);
		///
		///	sdaiSTRING				const char* val = "My Simple String";						string val = "My Simple String";
		///							sdaiPutAttr (instance, attribute, sdaiSTRING, val);			IFCEngine.sdaiPutAttr (instance, attribute, IFCEngine.sdaiSTRING, val);
		///
		///	sdaiUNICODE				const wchar_t* val = L"Any Unicode String";					string val = "Any Unicode String";
		///							sdaiPutAttr (instance, attribute, sdaiUNICODE, val);		IFCEngine.sdaiPutAttr (instance, attribute, IFCEngine.sdaiUNICODE, val);
		///
		///	sdaiEXPRESSSTRING		const char* val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";	string val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";
		///							sdaiPutAttr (instance, attribute, sdaiEXPRESSSTRING, val);	IFCEngine.sdaiPutAttr (instance, attribute, IFCEngine.sdaiEXPRESSSTRING, val);
		///
		///	sdaiINSTANCE			SdaiInstance val = sdaiCreateInstanceBN (model, "IFCSITE");	int_t val = IFCEngine.sdaiCreateInstanceBN (model, "IFCSITE");
		///							sdaiPutAttr (instance, attribute, sdaiINSTANCE, val);		IFCEngine.sdaiPutAttr (instance, attribute, IFCEngine.sdaiINSTANCE, val);
		///
		///	sdaiAGGR				SdaiAggr val = sdaiCreateAggr (inst, 0);					int_t val = sdaiCreateAggr (inst, 0);
		///							sdaiPutAttr (val, sdaiINSTANCE, inst);						IFCEngine.sdaiPutAttr (val, IFCEngine.sdaiINSTANCE, inst);
		///							sdaiPutAttr (instance, attribute, sdaiAGGR, val);			IFCEngine.sdaiPutAttr (instance, attribute, IFCEngine.sdaiAGGR, val);
		///
		///	sdaiADB					int_t integerValue = 123;									int_t integerValue = 123;	
		///							SdaiADB val = sdaiCreateADB (sdaiINTEGER, &integerValue);	int_t val = IFCEngine.sdaiCreateADB (IFCEngine.sdaiINTEGER, ref integerValue);
		///							sdaiPutADBTypePath (val, 1, "IFCINTEGER");					IFCEngine.sdaiPutADBTypePath (val, 1, "IFCINTEGER");
		///							sdaiPutAttr (instance, attribute, sdaiADB, val);			IFCEngine.sdaiPutAttr (instance, attribute, IFCEngine.sdaiADB, val);	
		///							...															...
		///							sdaiDeleteADB (val);	//	optional						IFCEngine.sdaiDeleteADB (val);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list		 $ (empty)
		///	sdaiINTEGER			Yes			 .			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			 .			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			 . 			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .			 .
		///	sdaiSTRING			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiUNICODE			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiEXPRESSSTRING	 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiPutAttr")]
		public static extern void sdaiPutAttr(int_t instance, int_t attribute, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttr")]
		public static extern void sdaiPutAttr(int_t instance, int_t attribute, int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttr")]
		public static extern void sdaiPutAttr(int_t instance, int_t attribute, int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttr")]
		public static extern void sdaiPutAttr(int_t instance, int_t attribute, int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttr")]
		public static extern void sdaiPutAttr(int_t instance, int_t attribute, int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttr")]
		public static extern void sdaiPutAttr(int_t instance, int_t attribute, int_t valueType, byte[] value);

		public static void sdaiPutAttr(int_t instance, int_t attribute, int_t valueType, string value)
		{
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				var bytes = stringToBytes(valueType, value);
				if (bytes != null)
				{
					sdaiPutAttr(instance, attribute, valueType, bytes);
				}
			}
		}

		/// <summary>
		///		sdaiPutAttrBN                                           (https://rdf.bg/ifcdoc/index.html?topic=sdaiPutAttrBN&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to put
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiPutAttrBN, and it works similarly for all put-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiPutAttrBN but valid for all put-functions)
		///
		///	valueType				C/C++															C#
		///
		///	sdaiINTEGER				int_t val = 123;												int_t val = 123;
		///							sdaiPutAttrBN (instance, "attrName", sdaiINTEGER, &val);		IFCEngine.sdaiPutAttrBN (instance, "attrName", IFCEngine.sdaiINTEGER, ref val);
		///
		///	sdaiREAL or sdaiNUMBER	double val = 123.456;											double val = 123.456;
		///							sdaiPutAttrBN (instance, "attrName", sdaiREAL, &val);			IFCEngine.sdaiPutAttrBN (instance, "attrName", IFCEngine.sdaiREAL, ref val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val = sdaiTRUE;										bool val = true;
		///							sdaiPutAttrBN (instance, "attrName", sdaiBOOLEAN, &val);		IFCEngine.sdaiPutAttrBN (instance, "attrName", IFCEngine.sdaiBOOLEAN, ref val);
		///
		///	sdaiLOGICAL				const TCHAR* val = "U";											string val = "U";
		///							sdaiPutAttrBN (instance, "attrName", sdaiLOGICAL, val);			IFCEngine.sdaiPutAttrBN (instance, "attrName", IFCEngine.sdaiLOGICAL, val);
		///
		///	sdaiENUM				const TCHAR* val = "NOTDEFINED";								string val = "NOTDEFINED";
		///							sdaiPutAttrBN (instance, "attrName", sdaiENUM, val);			IFCEngine.sdaiPutAttrBN (instance, "attrName", IFCEngine.sdaiENUM, val);
		///
		///	sdaiBINARY				const TCHAR* val = "0123456ABC";								string val = "0123456ABC";
		///							sdaiPutAttrBN (instance, "attrName", sdaiBINARY, val);			IFCEngine.sdaiPutAttrBN (instance, "attrName", IFCEngine.sdaiBINARY, val);
		///
		///	sdaiSTRING				const char* val = "My Simple String";							string val = "My Simple String";
		///							sdaiPutAttrBN (instance, "attrName", sdaiSTRING, val);			IFCEngine.sdaiPutAttrBN (instance, "attrName", IFCEngine.sdaiSTRING, val);
		///
		///	sdaiUNICODE				const wchar_t* val = L"Any Unicode String";						string val = "Any Unicode String";
		///							sdaiPutAttrBN (instance, "attrName", sdaiUNICODE, val);			IFCEngine.sdaiPutAttrBN (instance, "attrName", IFCEngine.sdaiUNICODE, val);
		///
		///	sdaiEXPRESSSTRING		const char* val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";		string val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";
		///							sdaiPutAttrBN (instance, "attrName", sdaiEXPRESSSTRING, val);	IFCEngine.sdaiPutAttrBN (instance, "attrName", IFCEngine.sdaiEXPRESSSTRING, val);
		///
		///	sdaiINSTANCE			SdaiInstance val = sdaiCreateInstanceBN (model, "IFCSITE");		int_t val = IFCEngine.sdaiCreateInstanceBN (model, "IFCSITE");
		///							sdaiPutAttrBN (instance, "attrName", sdaiINSTANCE, val);		IFCEngine.sdaiPutAttrBN (instance, "attrName", IFCEngine.sdaiINSTANCE, val);
		///
		///	sdaiAGGR				SdaiAggr val = sdaiCreateAggr (inst, 0);						int_t val = sdaiCreateAggr (inst, 0);
		///							sdaiPutAttr (val, sdaiINSTANCE, inst);							IFCEngine.sdaiPutAttr (val, IFCEngine.sdaiINSTANCE, inst);
		///							sdaiPutAttrBN (instance, "attrName", sdaiAGGR, val);			IFCEngine.sdaiPutAttrBN (instance, "attrName", IFCEngine.sdaiAGGR, val);
		///
		///	sdaiADB					int_t integerValue = 123;										int_t integerValue = 123;	
		///							SdaiADB val = sdaiCreateADB (sdaiINTEGER, &integerValue);		int_t val = IFCEngine.sdaiCreateADB (IFCEngine.sdaiINTEGER, ref integerValue);
		///							sdaiPutADBTypePath (val, 1, "IFCINTEGER");						IFCEngine.sdaiPutADBTypePath (val, 1, "IFCINTEGER");
		///							sdaiPutAttrBN (instance, "attrName", sdaiADB, val);				IFCEngine.sdaiPutAttrBN (instance, "attrName", IFCEngine.sdaiADB, val);	
		///							...																...
		///							sdaiDeleteADB (val);	//	optional							IFCEngine.sdaiDeleteADB (val);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list		 $ (empty)
		///	sdaiINTEGER			Yes			 .			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			 .			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			 . 			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .			 .
		///	sdaiSTRING			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiUNICODE			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiEXPRESSSTRING	 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .
		///
		///	Technically sdaiPutAttrBN will transform into the following call
		///		sdaiPutAttr(
		///				instance,
		///				sdaiGetAttrDefinition(
		///						sdaiGetInstanceType(
		///								instance
		///							),
		///						attributeName
		///					),
		///				valueType,
		///				value
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiPutAttrBN")]
		public static extern void sdaiPutAttrBN(int_t instance, string attributeName, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttrBN")]
		public static extern void sdaiPutAttrBN(int_t instance, string attributeName, int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttrBN")]
		public static extern void sdaiPutAttrBN(int_t instance, string attributeName, int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttrBN")]
		public static extern void sdaiPutAttrBN(int_t instance, string attributeName, int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttrBN")]
		public static extern void sdaiPutAttrBN(int_t instance, string attributeName, int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttrBN")]
		public static extern void sdaiPutAttrBN(int_t instance, string attributeName, int_t valueType, byte[] value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttrBN")]
		public static extern void sdaiPutAttrBN(int_t instance, byte[] attributeName, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttrBN")]
		public static extern void sdaiPutAttrBN(int_t instance, byte[] attributeName, int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttrBN")]
		public static extern void sdaiPutAttrBN(int_t instance, byte[] attributeName, int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttrBN")]
		public static extern void sdaiPutAttrBN(int_t instance, byte[] attributeName, int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttrBN")]
		public static extern void sdaiPutAttrBN(int_t instance, byte[] attributeName, int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAttrBN")]
		public static extern void sdaiPutAttrBN(int_t instance, byte[] attributeName, int_t valueType, byte[] value);

		public static void sdaiPutAttrBN(int_t instance, string attributeName, int_t valueType, string value)
		{
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				var bytes = stringToBytes(valueType, value);
				if (bytes != null)
				{
					sdaiPutAttrBN(instance, attributeName, valueType, bytes);
				}
			}
		}

		/// <summary>
		///		sdaiUnsetAttr                                           (https://rdf.bg/ifcdoc/index.html?topic=sdaiUnsetAttr&lang=CS64)
		///
		///	This call removes all data from a specific attribute for the given instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiUnsetAttr")]
		public static extern void sdaiUnsetAttr(int_t instance, int_t attribute);

		/// <summary>
		///		sdaiUnsetAttrBN                                         (https://rdf.bg/ifcdoc/index.html?topic=sdaiUnsetAttrBN&lang=CS64)
		///
		///	This call removes all data from a specific attribute for the given instance.
		///
		///	Technically it will transform into the following call
		///		sdaiUnsetAttr(
		///				instance,
		///				sdaiGetAttrDefinition(
		///						sdaiGetInstanceType(
		///								instance
		///							),
		///						attributeName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiUnsetAttrBN")]
		public static extern void sdaiUnsetAttrBN(int_t instance, string attributeName);

		[DllImport(libifcengine, EntryPoint = "sdaiUnsetAttrBN")]
		public static extern void sdaiUnsetAttrBN(int_t instance, byte[] attributeName);

		/// <summary>
		///		engiSetComment                                          (https://rdf.bg/ifcdoc/index.html?topic=engiSetComment&lang=CS64)
		///
		///	This call can be used to add a comment to an instance when exporting the content. The comment is available in the exported/saved IFC file.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiSetComment")]
		public static extern void engiSetComment(int_t instance, string comment);

		[DllImport(libifcengine, EntryPoint = "engiSetComment")]
		public static extern void engiSetComment(int_t instance, byte[] comment);

		/// <summary>
		///		engiGetInstanceLocalId                                  (https://rdf.bg/ifcdoc/index.html?topic=engiGetInstanceLocalId&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetInstanceLocalId")]
		public static extern Int64 engiGetInstanceLocalId(int_t instance);

		/// <summary>
		///		sdaiTestAttr                                            (https://rdf.bg/ifcdoc/index.html?topic=sdaiTestAttr&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiTestAttr")]
		public static extern int_t sdaiTestAttr(int_t instance, int_t attribute);

		/// <summary>
		///		sdaiTestAttrBN                                          (https://rdf.bg/ifcdoc/index.html?topic=sdaiTestAttrBN&lang=CS64)
		///
		///	Technically it will transform into the following call
		///		sdaiGetAttrDefinition(
		///				sdaiGetInstanceType(
		///						instance
		///					),
		///				attributeName
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiTestAttrBN")]
		public static extern int_t sdaiTestAttrBN(int_t instance, string attributeName);

		[DllImport(libifcengine, EntryPoint = "sdaiTestAttrBN")]
		public static extern int_t sdaiTestAttrBN(int_t instance, byte[] attributeName);

		/// <summary>
		///		sdaiCreateInstanceEI                                    (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateInstanceEI&lang=CS64)
		///
		///	This call creates an instance at a specific given express ID, the instance is only created if the express ID was not used yet.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateInstanceEI")]
		public static extern int_t sdaiCreateInstanceEI(int_t model, int_t entity, Int64 expressID);

		/// <summary>
		///		sdaiCreateInstanceBNEI                                  (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateInstanceBNEI&lang=CS64)
		///
		///	This call creates an instance at a specific given express ID, the instance is only created if the express ID was not used yet.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateInstanceBNEI")]
		public static extern int_t sdaiCreateInstanceBNEI(int_t model, string entityName, Int64 expressID);

		[DllImport(libifcengine, EntryPoint = "sdaiCreateInstanceBNEI")]
		public static extern int_t sdaiCreateInstanceBNEI(int_t model, byte[] entityName, Int64 expressID);

		/// <summary>
		///		sdaiCreateIterator                                      (https://rdf.bg/ifcdoc/index.html?topic=sdaiCreateIterator&lang=CS64)
		///
		///	This function creates an iterator associated with the specified aggregate instance.
		///	The iterator is positioned as if the sdaiBeginning function had been executed such that so that no
		///	member of the aggregate is referenced as the current member.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiCreateIterator")]
		public static extern int_t sdaiCreateIterator(int_t aggregate);

		/// <summary>
		///		sdaiDeleteIterator                                      (https://rdf.bg/ifcdoc/index.html?topic=sdaiDeleteIterator&lang=CS64)
		///
		///	This function deletes the specified iterator.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiDeleteIterator")]
		public static extern void sdaiDeleteIterator(int_t iterator);

		/// <summary>
		///		sdaiBeginning                                           (https://rdf.bg/ifcdoc/index.html?topic=sdaiBeginning&lang=CS64)
		///
		///	The function positions the iterator at the beginning of its associated aggregate instance such that there is no current member.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiBeginning")]
		public static extern void sdaiBeginning(int_t iterator);

		/// <summary>
		///		sdaiNext                                                (https://rdf.bg/ifcdoc/index.html?topic=sdaiNext&lang=CS64)
		///
		///	This function positions the iterator to the succeeding member of the associated aggregate instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiNext")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool sdaiNext(int_t iterator);

		/// <summary>
		///		sdaiPrevious                                            (https://rdf.bg/ifcdoc/index.html?topic=sdaiPrevious&lang=CS64)
		///
		///	This function positions the specified iterator so that the preceding member of its subject
		///	ordered aggregate instance shall become the current member.
		///	If the iterator is at the end of the aggregate, the last member becomes the current member.
		///	If the iterator is at the beginning of the aggregate no repositioning occur.
		///	If the iterator references the first member of the aggregate, the iterator is set at the beginning so there is no current member.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiPrevious")]
		public static extern int_t sdaiPrevious(int_t iterator);

		/// <summary>
		///		sdaiEnd                                                 (https://rdf.bg/ifcdoc/index.html?topic=sdaiEnd&lang=CS64)
		///
		///	This function positions the specified iterator at the end of the ordered aggregate instance members such that there is no current member.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiEnd")]
		public static extern void sdaiEnd(int_t iterator);

		/// <summary>
		///		sdaiIsMember                                            (https://rdf.bg/ifcdoc/index.html?topic=sdaiIsMember&lang=CS64)
		///
		///	The function determines whether the specified primitive or instance value is contained
		///	in the aggregate. In the case of aggregate members represented by ADBs, both the data value and data
		///	type are compared.
		///
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiIsMember, and it works similarly for all put-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiIsMember but valid for all put-functions)
		///
		///	valueType				C/C++														C#
		///
		///	sdaiINTEGER				int_t val = 123;											int_t val = 123;
		///							sdaiIsMember (sdaiINTEGER, &val);							IFCEngine.sdaiIsMember (IFCEngine.sdaiINTEGER, ref val);
		///
		///	sdaiREAL or sdaiNUMBER	double val = 123.456;										double val = 123.456;
		///							sdaiIsMember (sdaiREAL, &val);								IFCEngine.sdaiIsMember (IFCEngine.sdaiREAL, ref val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val = sdaiTRUE;									bool val = true;
		///							sdaiIsMember (sdaiBOOLEAN, &val);							IFCEngine.sdaiIsMember (IFCEngine.sdaiBOOLEAN, ref val);
		///
		///	sdaiLOGICAL				const TCHAR* val = "U";										string val = "U";
		///							sdaiIsMember (sdaiLOGICAL, val);							IFCEngine.sdaiIsMember (IFCEngine.sdaiLOGICAL, val);
		///
		///	sdaiENUM				const TCHAR* val = "NOTDEFINED";							string val = "NOTDEFINED";
		///							sdaiIsMember (sdaiENUM, val);								IFCEngine.sdaiIsMember (IFCEngine.sdaiENUM, val);
		///
		///	sdaiBINARY				const TCHAR* val = "0123456ABC";							string val = "0123456ABC";
		///							sdaiIsMember (sdaiBINARY, val);								IFCEngine.sdaiIsMember (IFCEngine.sdaiBINARY, val);
		///
		///	sdaiSTRING				const char* val = "My Simple String";						string val = "My Simple String";
		///							sdaiIsMember (sdaiSTRING, val);								IFCEngine.sdaiIsMember (IFCEngine.sdaiSTRING, val);
		///
		///	sdaiUNICODE				const wchar_t* val = L"Any Unicode String";					string val = "Any Unicode String";
		///							sdaiIsMember (sdaiUNICODE, val);							IFCEngine.sdaiIsMember (IFCEngine.sdaiUNICODE, val);
		///
		///	sdaiEXPRESSSTRING		const char* val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";	string val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";
		///							sdaiIsMember (sdaiEXPRESSSTRING, val);						IFCEngine.sdaiIsMember (IFCEngine.sdaiEXPRESSSTRING, val);
		///
		///	sdaiINSTANCE			SdaiInstance val = ...										int_t val = ...
		///							sdaiIsMember (sdaiINSTANCE, val);							IFCEngine.sdaiIsMember (IFCEngine.sdaiINSTANCE, val);
		///
		///	sdaiAGGR				SdaiAggr val = ...											int_t val = ...
		///							sdaiIsMember (sdaiAGGR, val);								IFCEngine.sdaiIsMember (IFCEngine.sdaiAGGR, val);
		///
		///	sdaiADB					SdaiADB val = ...											int_t val = ...
		///							sdaiIsMember (sdaiADB, val);								IFCEngine.sdaiIsMember (IFCEngine.sdaiADB, val);
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list		 $ (empty)
		///	sdaiINTEGER			Yes			 .			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			 .			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			 . 			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .			 .
		///	sdaiSTRING			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiUNICODE			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiEXPRESSSTRING	 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiIsMember")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool sdaiIsMember(int_t aggregate, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiIsMember")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool sdaiIsMember(int_t aggregate, int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiIsMember")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool sdaiIsMember(int_t aggregate, int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiIsMember")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool sdaiIsMember(int_t aggregate, int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiIsMember")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool sdaiIsMember(int_t aggregate, int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiIsMember")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool sdaiIsMember(int_t aggregate, int_t valueType, byte[] value);

		[return: MarshalAs(UnmanagedType.U1)]
		public static bool sdaiIsMember(int_t aggregate, int_t valueType, string value)
		{
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				var bytes = stringToBytes(valueType, value);
				if (bytes != null)
				{
					return sdaiIsMember(aggregate, valueType, bytes);
				}
			}
			return false;
		}

		/// <summary>
		///		sdaiGetAggrElementBoundByItr                            (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetAggrElementBoundByItr&lang=CS64)
		///
		///	The function returns the current value of the real precision, the string width, or the binary width
		///	for the current member referenced by the specified iterator.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetAggrElementBoundByItr")]
		public static extern int_t sdaiGetAggrElementBoundByItr(int_t iterator);

		/// <summary>
		///		sdaiGetAggrElementBoundByIndex                          (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetAggrElementBoundByIndex&lang=CS64)
		///
		///	The function returns the current value of the real precision, the string width, or the binary width 
		///	of the aggregate element at the specified index position in the specified ordered aggregate instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetAggrElementBoundByIndex")]
		public static extern int_t sdaiGetAggrElementBoundByIndex(int_t aggregate, int_t index);

		/// <summary>
		///		sdaiGetLowerBound                                       (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetLowerBound&lang=CS64)
		///
		///	The function returns the current value of the lower bound, or index, of the specified aggregate instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetLowerBound")]
		public static extern int_t sdaiGetLowerBound(int_t aggregate);

		/// <summary>
		///		sdaiGetUpperBound                                       (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetUpperBound&lang=CS64)
		///
		///	The function returns the current value of the upper bound, or index, of the specified aggregate instance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetUpperBound")]
		public static extern int_t sdaiGetUpperBound(int_t aggregate);

		/// <summary>
		///		sdaiGetLowerIndex                                       (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetLowerIndex&lang=CS64)
		///
		///	The function returns the value of the lower index of the specified array instance when it was created.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetLowerIndex")]
		public static extern int_t sdaiGetLowerIndex(int_t aggregate);

		/// <summary>
		///		sdaiGetUpperIndex                                       (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetUpperIndex&lang=CS64)
		///
		///	The function returns the value of the upper index of the specified array instance when it was created.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetUpperIndex")]
		public static extern int_t sdaiGetUpperIndex(int_t aggregate);

		/// <summary>
		///		sdaiUnsetArrayByIndex                                   (https://rdf.bg/ifcdoc/index.html?topic=sdaiUnsetArrayByIndex&lang=CS64)
		///
		///	The function restores the unset (not assigned a value) status of the member
		///	of the specified array at the specified index position.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiUnsetArrayByIndex")]
		public static extern void sdaiUnsetArrayByIndex(int_t array, int_t index);

		/// <summary>
		///		sdaiUnsetArrayByItr                                     (https://rdf.bg/ifcdoc/index.html?topic=sdaiUnsetArrayByItr&lang=CS64)
		///
		///	The function restores the unset (not assigned a value) status of a member at the
		///	position identified by the iterator in the array associated with the iterator.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiUnsetArrayByItr")]
		public static extern void sdaiUnsetArrayByItr(int_t iterator);

		/// <summary>
		///		sdaiReindexArray                                        (https://rdf.bg/ifcdoc/index.html?topic=sdaiReindexArray&lang=CS64)
		///
		///	The function resizes the specified array instance setting the lower, or upper index,
		///	or both, based upon the current population of the application schema.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiReindexArray")]
		public static extern void sdaiReindexArray(int_t array);

		/// <summary>
		///		sdaiResetArrayIndex                                     (https://rdf.bg/ifcdoc/index.html?topic=sdaiResetArrayIndex&lang=CS64)
		///
		///	The function shall resizes the specified array instance setting the lower and upper
		///	index with the specified values.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiResetArrayIndex")]
		public static extern void sdaiResetArrayIndex(int_t array, int_t lower, int_t upper);

		/// <summary>
		///		engiEnableDerivedAttributes                             (https://rdf.bg/ifcdoc/index.html?topic=engiEnableDerivedAttributes&lang=CS64)
		///
		///	The function enables calculation of derived attributes for sdaiGetAttr(BN) and other get value functions and dynamic aggregation indexes.
		///	Returns success flag.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiEnableDerivedAttributes")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiEnableDerivedAttributes(int_t model, [param: MarshalAs(UnmanagedType.U1)] bool enable);

		/// <summary>
		///		engiEvaluateAllDerivedAttributes                        (https://rdf.bg/ifcdoc/index.html?topic=engiEvaluateAllDerivedAttributes&lang=CS64)
		///
		///	The function evaluates and replaces all * with values, optionally can handle $ values as derived attributes.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiEvaluateAllDerivedAttributes")]
		public static extern void engiEvaluateAllDerivedAttributes(int_t model, [param: MarshalAs(UnmanagedType.U1)] bool includeNullValues);

		/// <summary>
		///		engiIsComplexEntity                                     (https://rdf.bg/ifcdoc/index.html?topic=engiIsComplexEntity&lang=CS64)
		///
		///	The function checks if instances of the specified entity are complex instances.
		///	You can use engiGetEntityParentEx to list components.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiIsComplexEntity")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiIsComplexEntity(int_t entity);

		/// <summary>
		///		setSegmentation                                         (https://rdf.bg/ifcdoc/index.html?topic=setSegmentation&lang=CS64)
		///
		///	This call sets the segmentation for any curved part of an object in case it is defined by a circle, ellipse, nurbs etc.
		///
		///	If segmentationParts is set to 0 it will fallback on the default setting (i.e. 36),
		///	it makes sense to change the segmentation depending on the entity type that is visualized.
		///
		///	in case segmentationLength is non-zero, this is the maximum length (in file length unit definition) of a segment
		///	For example a slightly curved wall with large size will get much more precise segmentation as the segmentLength
		///	will force the segmentation for the wall to increase.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "setSegmentation")]
		public static extern void setSegmentation(int_t model, int_t segmentationParts, double segmentationLength);

		/// <summary>
		///		getSegmentation                                         (https://rdf.bg/ifcdoc/index.html?topic=getSegmentation&lang=CS64)
		///
		///	This returns the set values for segmentationParts and segmentationLength. Both attributes are optional.
		///	The values can be changed through the API call setSegmentation().
		///	The default values are
		///		segmentationParts  = 36
		///		segmentationLength = 0.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getSegmentation")]
		public static extern void getSegmentation(int_t model, out int_t segmentationParts, out double segmentationLength);

		/// <summary>
		///		setEpsilon                                              (https://rdf.bg/ifcdoc/index.html?topic=setEpsilon&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "setEpsilon")]
		public static extern void setEpsilon(int_t model, int_t mask, double absoluteEpsilon, double relativeEpsilon);

		/// <summary>
		///		getEpsilon                                              (https://rdf.bg/ifcdoc/index.html?topic=getEpsilon&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getEpsilon")]
		public static extern int_t getEpsilon(int_t model, int_t mask, out double absoluteEpsilon, out double relativeEpsilon);

		//
		//  Controling API Calls
		//

		/// <summary>
		///		circleSegments                                          (https://rdf.bg/ifcdoc/index.html?topic=circleSegments&lang=CS64)
		///
		///	Please use the setSegmentation call, note it is now a call that is model dependent.
		///
		///	The circleSegments(circles, smallCircles) can be replaced with
		///		double	segmentationLength = 0.;
		///		getSegmentation(model, nullptr, &segmentationLength);
		///		setSegmentation(model, circles, segmentationLength);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "circleSegments")]
		public static extern void circleSegments(int_t circles, int_t smallCircles);

		/// <summary>
		///		setMaximumSegmentationLength                            (https://rdf.bg/ifcdoc/index.html?topic=setMaximumSegmentationLength&lang=CS64)
		///
		///	Please use setSegmentation call
		///
		///	The call setMaximumSegmentationLength(model, length) can be replaced with
		///		int_t segmentationParts = 0;
		///		getSegmentation(model, &segmentationParts, nullptr);
		///		setSegmentation(model, segmentationParts, length);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "setMaximumSegmentationLength")]
		public static extern void setMaximumSegmentationLength(int_t model, double length);

		/// <summary>
		///		getProjectUnitConversionFactor                          (https://rdf.bg/ifcdoc/index.html?topic=getProjectUnitConversionFactor&lang=CS64)
		///
		///	This function will return the conversion factor compared to the base SI unit.
		///
		///	The possible unitType values are all enumeration values from enumeration type IfcUnitEnum.
		///
		///	For example getProjectUnitConversionFactor(model, "LENGTHUNIT") returns 0.001 in case of MilliMeters.
		///
		///	Optional arguments unitPrefix (for example "MILLI"), unitName (if defined) and SIUnitName (for example "METRE") can be requested.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getProjectUnitConversionFactor")]
		public static extern double getProjectUnitConversionFactor(int_t model, string unitType, out IntPtr unitPrefix, out IntPtr unitName, out IntPtr SIUnitName);

		[DllImport(libifcengine, EntryPoint = "getProjectUnitConversionFactor")]
		public static extern double getProjectUnitConversionFactor(int_t model, byte[] unitType, out IntPtr unitPrefix, out IntPtr unitName, out IntPtr SIUnitName);

		/// <summary>
		///		getProjectUnitConversionFactorW                         (https://rdf.bg/ifcdoc/index.html?topic=getProjectUnitConversionFactorW&lang=CS64)
		///
		///	This function will return the conversion factor compared to the base SI unit.
		///
		///	The possible unitType values are all enumeration values from enumeration type IfcUnitEnum.
		///
		///	For example getProjectUnitConversionFactorW(model, L"LENGTHUNIT") returns 0.001 in case of MilliMeters.
		///
		///	Optional arguments unitPrefix (for example L"MILLI"), unitName (if defined) and SIUnitName (for example L"METRE") can be requested.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getProjectUnitConversionFactorW")]
		public static extern double getProjectUnitConversionFactorW(int_t model, string unitType, out IntPtr unitPrefix, out IntPtr unitName, out IntPtr SIUnitName);

		[DllImport(libifcengine, EntryPoint = "getProjectUnitConversionFactorW")]
		public static extern double getProjectUnitConversionFactorW(int_t model, byte[] unitType, out IntPtr unitPrefix, out IntPtr unitName, out IntPtr SIUnitName);

		/// <summary>
		///		getUnitInstanceConversionFactor                         (https://rdf.bg/ifcdoc/index.html?topic=getUnitInstanceConversionFactor&lang=CS64)
		///
		///	This function will return the conversion factor compared to the base SI unit.
		///
		///	The unitType is derived from the instance.
		///
		///	For example getUnitInstanceConversionFactor(myInstance) returns 0.001 in case of MilliMeters if the instance defines a length unit.
		///
		///	Optional arguments unitType (for example "LENGTHUNIT"), unitPrefix (for example "MILLI"), unitName (if defined) and SIUnitName (for example "METRE") can be requested.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getUnitInstanceConversionFactor")]
		public static extern double getUnitInstanceConversionFactor(int_t unitInstance, out IntPtr unitType, out IntPtr unitPrefix, out IntPtr unitName, out IntPtr SIUnitName);

		/// <summary>
		///		getUnitInstanceConversionFactorW                        (https://rdf.bg/ifcdoc/index.html?topic=getUnitInstanceConversionFactorW&lang=CS64)
		///
		///	This function will return the conversion factor compared to the base SI unit.
		///
		///	The unitType is derived from the instance.
		///
		///	For example getUnitInstanceConversionFactorW(myInstance) returns 0.001 in case of MilliMeters if the instance defines a length unit.
		///
		///	Optional arguments unitType (for example L"LENGTHUNIT"), unitPrefix (for example L"MILLI"), unitName (if defined) and SIUnitName (for example L"METRE") can be requested.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getUnitInstanceConversionFactorW")]
		public static extern double getUnitInstanceConversionFactorW(int_t unitInstance, out IntPtr unitType, out IntPtr unitPrefix, out IntPtr unitName, out IntPtr SIUnitName);

		/// <summary>
		///		setBRepProperties                                       (https://rdf.bg/ifcdoc/index.html?topic=setBRepProperties&lang=CS64)
		///
		///	This call can be used to optimize Boundary Representation or Mesh geometries.
		///
		///	In many cases geometry within an IFC file is not semantically rich similar to an extruded profile or polygon,
		///	bounded surfaces or results from boolean operations on top of basic parametric shapes. Depending on how such geometries are stored very often
		///	only vertices and triangles or polygons based on these vertices are available. Looking at the shape however, they meant to represent often 
		///	parametric surfaces. In case normal and surface boundary information is missing in the IFC file this call allows automatic recalculation of such
		///	information.
		///
		///		consistencyCheck
		///			bit0  (1)		merge elements in the vertex array are duplicated (epsilon used as distance)
		///			bit1  (2)		remove elements in the vertex array that are not referenced by elements in the index array (interpreted as SET if flags are defined)
		///			bit2  (4)		merge polygons placed in the same plane and sharing at least one edge
		///			bit3  (8)		merge polygons advanced (check of polygons have the opposite direction and are overlapping, but don't share points)
		///			bit4  (16)		check if faces are wrongly turned opposite from each other
		///			bit5  (32)		check if faces are inside-out
		///			bit6  (64)		check if faces result in solid, if not generate both sided faces
		///			bit7  (128)		invert direction of the face/normal information
		///			bit8  (256)		export all faces as one conceptual face
		///			bit9  (512)		remove irrelevant intermediate points on lines
		///			bit10 (1024)	check and repair faces that are not defined in a perfect plane
		///
		///		fraction
		///			To compare adjacent faces, they will be defined as being part of the same conceptual face if the fraction
		///			value is larger then the dot product of the normal vector's of the individual faces.
		///
		///		epsilon
		///			This value is used to compare vertex elements, if vertex elements should be merged and the distance is smaller than this epsilon value
		///			then it will be defined as equal
		///
		///		maxVerticesSize
		///			if 0 this setting is applied to all BoundaryRepresentation/Mesh based geometries
		///			if larger than 0 it is applied to BoundaryRepresentation/Mesh based geometries with vertices size smaller or equal to the given number
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "setBRepProperties")]
		public static extern void setBRepProperties(int_t model, Int64 consistencyCheck, double fraction, double epsilon, int_t maxVerticesSize);

		/// <summary>
		///		cleanMemory                                             (https://rdf.bg/ifcdoc/index.html?topic=cleanMemory&lang=CS64)
		///
		///	This call forces cleaning of memory allocated.
		///	The following mode values are effected:
		///		0	non-cached geometry tree structures
		///		1	cached and non-cached geometry tree structures + resetting buffers for internally used Geometry Kernel instance
		///		3	cached and non-cached geometry tree structures
		///		4	clean memory allocated within a session for ADB structures and string values (including enumerations requested as wide char).
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "cleanMemory")]
		public static extern void cleanMemory(int_t model, int_t mode);

		/// <summary>
		///		internalGetP21Line                                      (https://rdf.bg/ifcdoc/index.html?topic=internalGetP21Line&lang=CS64)
		///
		///	Returns the line STEP/Express ID of an instance
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "internalGetP21Line")]
		public static extern Int64 internalGetP21Line(int_t instance);

		/// <summary>
		///		internalForceInstanceFromP21Line                        (https://rdf.bg/ifcdoc/index.html?topic=internalForceInstanceFromP21Line&lang=CS64)
		///
		///	Returns an instance based on the model and STEP/Express ID (even when the instance itself might be non-existant).
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "internalForceInstanceFromP21Line")]
		public static extern int_t internalForceInstanceFromP21Line(int_t model, Int64 P21Line);

		/// <summary>
		///		internalGetInstanceFromP21Line                          (https://rdf.bg/ifcdoc/index.html?topic=internalGetInstanceFromP21Line&lang=CS64)
		///
		///	Returns an instance based on the model and STEP/Express ID
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "internalGetInstanceFromP21Line")]
		public static extern int_t internalGetInstanceFromP21Line(int_t model, Int64 P21Line);

		/// <summary>
		///		internalGetXMLID                                        (https://rdf.bg/ifcdoc/index.html?topic=internalGetXMLID&lang=CS64)
		///
		///	In case an XML file is loaded the XML ID values are kept in memory and can be retrieved through this API call.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "internalGetXMLID")]
		public static extern IntPtr internalGetXMLID(int_t instance, out IntPtr XMLID);

		public static string internalGetXMLID(int_t instance)
		{
			IntPtr XMLID = IntPtr.Zero;
			internalGetXMLID(instance, out XMLID);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(XMLID) ?? string.Empty;
		}

		/// <summary>
		///		setStringUnicode                                        (https://rdf.bg/ifcdoc/index.html?topic=setStringUnicode&lang=CS64)
		///
		///	Set mode of interpretation for arguments of type char*
		///		0 - char* (default)
		///		1 - wchar_t*
		///		2 - char16_t*
		///		4 - char32_t*
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "setStringUnicode")]
		public static extern int_t setStringUnicode(int_t unicode);

		/// <summary>
		///		getStringUnicode                                        (https://rdf.bg/ifcdoc/index.html?topic=getStringUnicode&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getStringUnicode")]
		public static extern int_t getStringUnicode();

		/// <summary>
		///		engiSetStringEncoding                                   (https://rdf.bg/ifcdoc/index.html?topic=engiSetStringEncoding&lang=CS64)
		///
		///	Sets encoding for sdaiSTRING data type in put and get functions
		///	if model is NULL it will set codepage for models, created after the call or for contexts when model is not known
		///	returns 1 when successful of 0 when fails.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiSetStringEncoding")]
		public static extern int_t engiSetStringEncoding(int_t model, byte encoding);

		/// <summary>
		///		setFilter                                               (https://rdf.bg/ifcdoc/index.html?topic=setFilter&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "setFilter")]
		public static extern void setFilter(int_t model, int_t setting, int_t mask);

		/// <summary>
		///		getFilter                                               (https://rdf.bg/ifcdoc/index.html?topic=getFilter&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getFilter")]
		public static extern int_t getFilter(int_t model, int_t mask);

		/// <summary>
		///		setSerialization                                        (https://rdf.bg/ifcdoc/index.html?topic=setSerialization&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "setSerialization")]
		public static extern void setSerialization(int_t model, int_t setting, int_t mask);

		/// <summary>
		///		getSerialization                                        (https://rdf.bg/ifcdoc/index.html?topic=getSerialization&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getSerialization")]
		public static extern int_t getSerialization(int_t model, int_t mask);

		//
		//  Uncategorized API Calls
		//

		/// <summary>
		///		xxxxGetEntityAndSubTypesExtent                          (https://rdf.bg/ifcdoc/index.html?topic=xxxxGetEntityAndSubTypesExtent&lang=CS64)
		///
		///	Model input parameter is irrelevant, but is required for backwards compatibility.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "xxxxGetEntityAndSubTypesExtent")]
		public static extern int_t xxxxGetEntityAndSubTypesExtent(int_t model, int_t entity);

		/// <summary>
		///		xxxxGetEntityAndSubTypesExtentBN                        (https://rdf.bg/ifcdoc/index.html?topic=xxxxGetEntityAndSubTypesExtentBN&lang=CS64)
		///
		///	Technically xxxxGetEntityAndSubTypesExtentBN will transform into the following call
		///		xxxxGetEntityAndSubTypesExtent(
		///				model,
		///				sdaiGetEntity(
		///						model,
		///						entityName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "xxxxGetEntityAndSubTypesExtentBN")]
		public static extern int_t xxxxGetEntityAndSubTypesExtentBN(int_t model, string entityName);

		[DllImport(libifcengine, EntryPoint = "xxxxGetEntityAndSubTypesExtentBN")]
		public static extern int_t xxxxGetEntityAndSubTypesExtentBN(int_t model, byte[] entityName);

		/// <summary>
		///		xxxxGetAllInstances                                     (https://rdf.bg/ifcdoc/index.html?topic=xxxxGetAllInstances&lang=CS64)
		///
		///	This call returns an aggregation containing all instances.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "xxxxGetAllInstances")]
		public static extern int_t xxxxGetAllInstances(int_t model);

		/// <summary>
		///		xxxxGetInstancesUsing                                   (https://rdf.bg/ifcdoc/index.html?topic=xxxxGetInstancesUsing&lang=CS64)
		///
		///	This call returns an aggregation containing all instances referencing the given instance.
		///
		///	note: this is independent from if there are inverse relations defining such an aggregation or parts of it.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "xxxxGetInstancesUsing")]
		public static extern int_t xxxxGetInstancesUsing(int_t instance);

		/// <summary>
		///		xxxxDeleteFromAggregation                               (https://rdf.bg/ifcdoc/index.html?topic=xxxxDeleteFromAggregation&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "xxxxDeleteFromAggregation")]
		public static extern int_t xxxxDeleteFromAggregation(int_t instance, int_t aggregate, int_t elementIndex);

		/// <summary>
		///		xxxxGetAttrDefinitionByValue                            (https://rdf.bg/ifcdoc/index.html?topic=xxxxGetAttrDefinitionByValue&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "xxxxGetAttrDefinitionByValue")]
		public static extern int_t xxxxGetAttrDefinitionByValue(int_t instance, out IntPtr value);

		/// <summary>
		///		iterateOverInstances                                    (https://rdf.bg/ifcdoc/index.html?topic=iterateOverInstances&lang=CS64)
		///
		///	This function iterates over all available instances loaded in memory, it is the fastest way to find all instances.
		///	Argument entity and entityName are both optional and if non-zero are filled with respectively the entity handle and entity name as char array.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "iterateOverInstances")]
		public static extern int_t iterateOverInstances(int_t model, int_t instance, out int_t entity, out IntPtr entityName);

		/// <summary>
		///		sdaiGetAggrByIterator                                   (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetAggrByIterator&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to get and
		///	value argument where the caller should provide a buffer, and the function will write the result to.
		///
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiGetAggrByIterator, and it works similarly for all get-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///	The Table 2 shows what valueType can be fulfilled depending on actual model data.
		///	On success get-function will return non-zero. More precisely, according to ISO 10303-24-2001 on success they return content of
		///	value argument (*value) for sdaiADB, sdaiAGGR, or sdaiINSTANCE or value argument itself for other types (it has no useful meaning for C#).
		///	All get-functions return NULL and set value to 0 if model data are incompatible with requested valueType.
		///	Furthermore:
		///	- for unset ($) data all get-functions return NULL and set value to 0, except when valueType = sdaiEXPRESSSTRING
		///	- for derived (*), depending on engiEnableDerivedAttributes, and except valueType = sdaiEXPRESSSTRING:
		///	   -- either calculate and follow these rues for calculated value
		///	   -- or handles it as unset ($)
		///	- if valueType = sdaiEXPRESSSTRING and data is unset ($) or derived (*), get-function will return NULL but set value to "$" or "*" respectively for any engiEnableDerivedAttributes state
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiGetAggrByIterator but valid for all get-functions)
		///
		///	valueType				C/C++															C#
		///
		///	sdaiINTEGER				int_t val;														int_t val;
		///							sdaiGetAggrByIterator (iterator, sdaiINTEGER, &val);			IFCEngine.sdaiGetAggrByIterator (iterator, IFCEngine.sdaiINTEGER, out val);
		///
		///	sdaiREAL or sdaiNUMBER	double val;														double val;
		///							sdaiGetAggrByIterator (iterator, sdaiREAL, &val);				IFCEngine.sdaiGetAggrByIterator (iterator, IFCEngine.sdaiREAL, out val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val;												bool val;
		///							sdaiGetAggrByIterator (iterator, sdaiBOOLEAN, &val);			IFCEngine.sdaiGetAggrByIterator (iterator, IFCEngine.sdaiBOOLEAN, out val);
		///
		///	sdaiLOGICAL				const TCHAR* val;												string val;
		///							sdaiGetAggrByIterator (iterator, sdaiLOGICAL, &val);			IFCEngine.sdaiGetAggrByIterator (iterator, IFCEngine.sdaiLOGICAL, out val);
		///
		///	sdaiENUM				const TCHAR* val;												string val;
		///							sdaiGetAggrByIterator (iterator, sdaiENUM, &val);				IFCEngine.sdaiGetAggrByIterator (iterator, IFCEngine.sdaiENUM, out val);
		///
		///	sdaiBINARY				const TCHAR* val;												string val;
		///							sdaiGetAggrByIterator (iterator, sdaiBINARY, &val);				IFCEngine.sdaiGetAggrByIterator (iterator, IFCEngine.sdaiBINARY, out val);
		///
		///	sdaiSTRING				const char* val;												string val;
		///							sdaiGetAggrByIterator (iterator, sdaiSTRING, &val);				IFCEngine.sdaiGetAggrByIterator (iterator, IFCEngine.sdaiSTRING, out val);
		///
		///	sdaiUNICODE				const wchar_t* val;												string val;
		///							sdaiGetAggrByIterator (iterator, sdaiUNICODE, &val);			IFCEngine.sdaiGetAggrByIterator (iterator, IFCEngine.sdaiUNICODE, out val);
		///
		///	sdaiEXPRESSSTRING		const char* val;												string val;
		///							sdaiGetAggrByIterator (iterator, sdaiEXPRESSSTRING, &val);		IFCEngine.sdaiGetAggrByIterator (iterator, IFCEngine.sdaiEXPRESSSTRING, out val);
		///
		///	sdaiINSTANCE			SdaiInstance val;												int_t val;
		///							sdaiGetAggrByIterator (iterator, sdaiINSTANCE, &val);			IFCEngine.sdaiGetAggrByIterator (iterator, IFCEngine.sdaiINSTANCE, out val);
		///
		///	sdaiAGGR				SdaiAggr aggr;													int_t aggr;
		///							sdaiGetAggrByIterator (iterator, sdaiAGGR, &aggr);				IFCEngine.sdaiGetAggrByIterator (iterator, IFCEngine.sdaiAGGR, out aggr);
		///
		///	sdaiADB					SdaiADB adb = sdaiCreateEmptyADB();								int_t adb = IFCEngine.sdaiCreateEmptyADB();
		///							sdaiGetAggrByIterator (iterator, sdaiADB, adb);					IFCEngine.sdaiGetAggrByIterator (iterator, IFCEngine.sdaiADB, adb);
		///							...																...
		///							sdaiDeleteADB (adb);	//	optional							IFCEngine.sdaiDeleteADB (adb);	//	optional
		///
		///							SdaiADB adb = nullptr;											int_t adb = 0;	//	it is important to initialize
		///							sdaiGetAggrByIterator (iterator, sdaiADB, &adb);				IFCEngine.sdaiGetAggrByIterator (iterator, IFCEngine.sdaiADB, out adb);
		///							...																...
		///							sdaiDeleteADB (adb);	//	optional							IFCEngine.sdaiDeleteADB (adb);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiCreateEmptyADB and sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list
		///	sdaiINTEGER			Yes			Yes *		 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			Yes			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			Yes			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiSTRING			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiUNICODE			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiEXPRESSSTRING	Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes
		///
		///	(Non-standard extensions) sdaiGetADBValue: sdaiADB is allowed and will success when sdaiGetADBTypePath is not NULL, returning ABD value has type path element removed.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetAggrByIterator")]
		public static extern int_t sdaiGetAggrByIterator(int_t iterator, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] out bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAggrByIterator")]
		public static extern int_t sdaiGetAggrByIterator(int_t iterator, int_t valueType, out int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAggrByIterator")]
		public static extern int_t sdaiGetAggrByIterator(int_t iterator, int_t valueType, out double value);

		[DllImport(libifcengine, EntryPoint = "sdaiGetAggrByIterator")]
		public static extern int_t sdaiGetAggrByIterator(int_t iterator, int_t valueType, out IntPtr value);

		public static int_t sdaiGetAggrByIterator(int_t iterator, int_t valueType, out string value)
		{
			value = string.Empty;
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				IntPtr ptr = IntPtr.Zero;
				var ret = sdaiGetAggrByIterator(iterator, valueType, out ptr);
				if (ret != 0 && ptr != IntPtr.Zero)
				{
					value = marshalPtrToString(valueType, ptr) ?? string.Empty;
					return ret;
				}
			}
			return 0;
		}

		/// <summary>
		///		sdaiPutAggrByIterator                                   (https://rdf.bg/ifcdoc/index.html?topic=sdaiPutAggrByIterator&lang=CS64)
		///
		///	valueType argument to specify what type of data caller wants to put
		///	Table 1 shows type of buffer the caller should provide depending on the valueType for sdaiPutAggrByIterator, and it works similarly for all put-functions.
		///	Note: with SDAI API it is impossible to check buffer type at compilation or execution time and this is responsibility of a caller to ensure that
		///		  requested valueType is matching with the value argument, a mismatch will lead to unpredictable results.
		///
		///
		///	Table 1 – Required value buffer depending on valueType (on the example of sdaiPutAggrByIterator but valid for all put-functions)
		///
		///	valueType				C/C++														C#
		///
		///	sdaiINTEGER				int_t val = 123;											int_t val = 123;
		///							sdaiPutAggrByIterator (iterator, sdaiINTEGER, &val);		IFCEngine.sdaiPutAggrByIterator (iterator, IFCEngine.sdaiINTEGER, ref val);
		///
		///	sdaiREAL or sdaiNUMBER	double val = 123.456;										double val = 123.456;
		///							sdaiPutAggrByIterator (iterator, sdaiREAL, &val);			IFCEngine.sdaiPutAggrByIterator (iterator, IFCEngine.sdaiREAL, ref val);
		///
		///	sdaiBOOLEAN				SdaiBoolean val = sdaiTRUE;									bool val = true;
		///							sdaiPutAggrByIterator (iterator, sdaiBOOLEAN, &val);		IFCEngine.sdaiPutAggrByIterator (iterator, IFCEngine.sdaiBOOLEAN, ref val);
		///
		///	sdaiLOGICAL				const TCHAR* val = "U";										string val = "U";
		///							sdaiPutAggrByIterator (iterator, sdaiLOGICAL, val);			IFCEngine.sdaiPutAggrByIterator (iterator, IFCEngine.sdaiLOGICAL, val);
		///
		///	sdaiENUM				const TCHAR* val = "NOTDEFINED";							string val = "NOTDEFINED";
		///							sdaiPutAggrByIterator (iterator, sdaiENUM, val);			IFCEngine.sdaiPutAggrByIterator (iterator, IFCEngine.sdaiENUM, val);
		///
		///	sdaiBINARY				const TCHAR* val = "0123456ABC";							string val = "0123456ABC";
		///							sdaiPutAggrByIterator (iterator, sdaiBINARY, val);			IFCEngine.sdaiPutAggrByIterator (iterator, IFCEngine.sdaiBINARY, val);
		///
		///	sdaiSTRING				const char* val = "My Simple String";						string val = "My Simple String";
		///							sdaiPutAggrByIterator (iterator, sdaiSTRING, val);			IFCEngine.sdaiPutAggrByIterator (iterator, IFCEngine.sdaiSTRING, val);
		///
		///	sdaiUNICODE				const wchar_t* val = L"Any Unicode String";					string val = "Any Unicode String";
		///							sdaiPutAggrByIterator (iterator, sdaiUNICODE, val);			IFCEngine.sdaiPutAggrByIterator (iterator, IFCEngine.sdaiUNICODE, val);
		///
		///	sdaiEXPRESSSTRING		const char* val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";	string val = "EXPRESS format, i.e. \\X2\\00FC\\X0\\";
		///							sdaiPutAggrByIterator (iterator, sdaiEXPRESSSTRING, val);	IFCEngine.sdaiPutAggrByIterator (iterator, IFCEngine.sdaiEXPRESSSTRING, val);
		///
		///	sdaiINSTANCE			SdaiInstance val = sdaiCreateInstanceBN (model, "IFCSITE");	int_t val = IFCEngine.sdaiCreateInstanceBN (model, "IFCSITE");
		///							sdaiPutAggrByIterator (iterator, sdaiINSTANCE, val);		IFCEngine.sdaiPutAggrByIterator (iterator, IFCEngine.sdaiINSTANCE, val);
		///
		///	sdaiAGGR				SdaiAggr val = sdaiCreateAggr (inst, 0);					int_t val = sdaiCreateAggr (inst, 0);
		///							sdaiPutAttr (val, sdaiINSTANCE, inst);						IFCEngine.sdaiPutAttr (val, IFCEngine.sdaiINSTANCE, inst);
		///							sdaiPutAggrByIterator (iterator, sdaiAGGR, val);			IFCEngine.sdaiPutAggrByIterator (iterator, IFCEngine.sdaiAGGR, val);
		///
		///	sdaiADB					int_t integerValue = 123;									int_t integerValue = 123;	
		///							SdaiADB val = sdaiCreateADB (sdaiINTEGER, &integerValue);	int_t val = IFCEngine.sdaiCreateADB (IFCEngine.sdaiINTEGER, ref integerValue);
		///							sdaiPutADBTypePath (val, 1, "IFCINTEGER");					IFCEngine.sdaiPutADBTypePath (val, 1, "IFCINTEGER");
		///							sdaiPutAggrByIterator (iterator, sdaiADB, val);				IFCEngine.sdaiPutAggrByIterator (iterator, IFCEngine.sdaiADB, val);	
		///							...															...
		///							sdaiDeleteADB (val);	//	optional						IFCEngine.sdaiDeleteADB (val);	//	optional
		///
		///	TCHAR is “char” or “wchar_t” depending on setStringUnicode.
		///	(Non-standard behavior) sdaiLOGICAL behaves differently from ISO 10303-24-2001: it expects char* while standard declares int_t.
		///	(Non-standard extension) sdiADB has an option to work without sdaiDeleteADB as shown in the table (all open ADB's will be deleted on model close).
		///
		///
		///	Table 2 - valueType can be requested depending on actual model data.
		///
		///	valueType		Works for following values in the model
		///				 	  integer	   real		.T. or .F.	   .U.		other enum	  binary	  string	 instance	   list		 $ (empty)
		///	sdaiINTEGER			Yes			 .			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiREAL			 .			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiNUMBER			 . 			Yes			 .			 .			 .			 .			 .			 .			 .			 .
		///	sdaiBOOLEAN			 .			 .			Yes			 .			 .			 .			 .			 .			 .			 .
		///	sdaiLOGICAL			 .			 .			Yes			Yes			 .			 .			 .			 .			 .			 .
		///	sdaiENUM			 .			 .			Yes			Yes			Yes			 .			 .			 .			 .			 .
		///	sdaiBINARY			 .			 .			 .			 .			 .			Yes			 .			 .			 .			 .
		///	sdaiSTRING			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiUNICODE			 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiEXPRESSSTRING	 .			 .			 .			 .			 .			 .			Yes			 .			 .			 .
		///	sdaiINSTANCE		 .			 .			 .			 .			 .			 .			 .			Yes			 .			 .
		///	sdaiAGGR			 .			 .			 .			 .			 .			 .			 .			 .			Yes			 .
		///	sdaiADB				Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			Yes			 .
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiPutAggrByIterator")]
		public static extern void sdaiPutAggrByIterator(int_t iterator, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] ref bool value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAggrByIterator")]
		public static extern void sdaiPutAggrByIterator(int_t iterator, int_t valueType, ref int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAggrByIterator")]
		public static extern void sdaiPutAggrByIterator(int_t iterator, int_t valueType, int_t value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAggrByIterator")]
		public static extern void sdaiPutAggrByIterator(int_t iterator, int_t valueType, ref double value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAggrByIterator")]
		public static extern void sdaiPutAggrByIterator(int_t iterator, int_t valueType, ref IntPtr value);

		[DllImport(libifcengine, EntryPoint = "sdaiPutAggrByIterator")]
		public static extern void sdaiPutAggrByIterator(int_t iterator, int_t valueType, byte[] value);

		public static void sdaiPutAggrByIterator(int_t iterator, int_t valueType, string value)
		{
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				var bytes = stringToBytes(valueType, value);
				if (bytes != null)
				{
					sdaiPutAggrByIterator(iterator, valueType, bytes);
				}
			}
		}

		/// <summary>
		///		internalSetLink                                         (https://rdf.bg/ifcdoc/index.html?topic=internalSetLink&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "internalSetLink")]
		public static extern void internalSetLink(int_t instance, string attributeName, int_t linked_id);

		[DllImport(libifcengine, EntryPoint = "internalSetLink")]
		public static extern void internalSetLink(int_t instance, byte[] attributeName, int_t linked_id);

		/// <summary>
		///		internalAddAggrLink                                     (https://rdf.bg/ifcdoc/index.html?topic=internalAddAggrLink&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "internalAddAggrLink")]
		public static extern void internalAddAggrLink(int_t aggregate, int_t linked_id);

		/// <summary>
		///		engiGetNotReferedAggr                                   (https://rdf.bg/ifcdoc/index.html?topic=engiGetNotReferedAggr&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetNotReferedAggr")]
		public static extern void engiGetNotReferedAggr(int_t model, out int_t value);

		/// <summary>
		///		engiGetAttributeAggr                                    (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttributeAggr&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttributeAggr")]
		public static extern void engiGetAttributeAggr(int_t instance, out int_t value);

		/// <summary>
		///		sdaiErrorQuery                                          (https://rdf.bg/ifcdoc/index.html?topic=sdaiErrorQuery&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiErrorQuery")]
		public static extern int_t sdaiErrorQuery();

		//
		//  Geometry Kernel related API Calls
		//

		/// <summary>
		///		InitializeMultiThreading                                (https://rdf.bg/ifcdoc/index.html?topic=InitializeMultiThreading&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "InitializeMultiThreading")]
		public static extern int_t InitializeMultiThreading(int_t model, int_t threadCount);

		/// <summary>
		///		CreateOwlModelMultiThreadingWrapper                     (https://rdf.bg/ifcdoc/index.html?topic=CreateOwlModelMultiThreadingWrapper&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "CreateOwlModelMultiThreadingWrapper")]
		public static extern int_t CreateOwlModelMultiThreadingWrapper(int_t model, Int64 owlModel, int_t threadIndex);

		/// <summary>
		///		owlGetModel                                             (https://rdf.bg/ifcdoc/index.html?topic=owlGetModel&lang=CS64)
		///
		///	Returns a handle to the model within the Geometry Kernel.
		///
		///	Note: the STEP Engine uses one or more models within the Geometry Kernel to generate design trees
		///		  within the Geometry Kernel. All Geometry Kernel calls can be called with the STEP model handle also,
		///		  however most correct would be to get and use the Geometry Kernel handle.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "owlGetModel")]
		public static extern void owlGetModel(int_t model, out Int64 owlModel);

		/// <summary>
		///		owlConnectModel                                         (https://rdf.bg/ifcdoc/index.html?topic=owlConnectModel&lang=CS64)
		///
		///	By default a model for the Geometry Modelling Kernel will be created once required on-the-fly.
		///
		///	This call allows a user to use an existing model that will be connected. This connected model
		///	will not be destroyed at closing of the STEP model, i.e. within sdaiCloseModel().
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "owlConnectModel")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool owlConnectModel(int_t model, Int64 owlModel);

		/// <summary>
		///		owlGetInstance                                          (https://rdf.bg/ifcdoc/index.html?topic=owlGetInstance&lang=CS64)
		///
		///	Returns a handle to the instance representing the head of design tree within the Geometry Kernel.
		///
		///	Note: the STEP Engine uses one or more models within the Geometry Kernel to generate design trees
		///		  within the Geometry Kernel. All Geometry Kernel calls can be called with the STEP instance handle also,
		///		  however most correct would be to get and use the Geometry Kernel handle.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "owlGetInstance")]
		public static extern void owlGetInstance(int_t model, int_t instance, out Int64 owlInstance);

		/// <summary>
		///		owlMaterialInstance                                     (https://rdf.bg/ifcdoc/index.html?topic=owlMaterialInstance&lang=CS64)
		///
		///	deprecated, if you use this call, please contact us
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "owlMaterialInstance")]
		public static extern void owlMaterialInstance(int_t instanceBase, int_t instanceContext, out Int64 owlInstance);

		/// <summary>
		///		owlBuildInstance                                        (https://rdf.bg/ifcdoc/index.html?topic=owlBuildInstance&lang=CS64)
		///
		///	Returns a handle to the instance representing the head of design tree within the Geometry Kernel.
		///	If no design tree is created yet it will be created on-the-fly.
		///
		///	Note: the STEP Engine uses one or more models within the Geometry Kernel to generate design trees
		///		  within the Geometry Kernel. All Geometry Kernel calls can be called with the STEP instance handle also,
		///		  however most correct would be to get and use the Geometry Kernel handle.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "owlBuildInstance")]
		public static extern void owlBuildInstance(int_t model, int_t instance, out Int64 owlInstance);

		/// <summary>
		///		owlBuildInstanceMT                                      (https://rdf.bg/ifcdoc/index.html?topic=owlBuildInstanceMT&lang=CS64)
		///
		///	Returns a handle to the instance representing the head of design tree within the Geometry Kernel.
		///	If no design tree is created yet it will be created on-the-fly.
		///
		///	Note: the STEP Engine uses one or more models within the Geometry Kernel to generate design trees
		///		  within the Geometry Kernel. All Geometry Kernel calls can be called with the STEP instance handle also,
		///		  however most correct would be to get and use the Geometry Kernel handle.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "owlBuildInstanceMT")]
		public static extern Int64 owlBuildInstanceMT(int_t instance, int_t model);

		/// <summary>
		///		owlBuildInstanceInContext                               (https://rdf.bg/ifcdoc/index.html?topic=owlBuildInstanceInContext&lang=CS64)
		///
		///	Returns a handle to the instance representing the head of design tree within the Geometry Kernel.
		///	If no design tree is created yet it will be created on-the-fly.
		///
		///	Note: the STEP Engine uses one or more models within the Geometry Kernel to generate design trees
		///		  within the Geometry Kernel. All Geometry Kernel calls can be called with the STEP instance handle also,
		///		  however most correct would be to get and use the Geometry Kernel handle.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "owlBuildInstanceInContext")]
		public static extern void owlBuildInstanceInContext(int_t instanceBase, int_t instanceContext, out Int64 owlInstance);

		/// <summary>
		///		owlBuildInstanceInContextMT                             (https://rdf.bg/ifcdoc/index.html?topic=owlBuildInstanceInContextMT&lang=CS64)
		///
		///	Returns a handle to the instance representing the head of design tree within the Geometry Kernel.
		///	If no design tree is created yet it will be created on-the-fly.
		///
		///	Note: the STEP Engine uses one or more models within the Geometry Kernel to generate design trees
		///		  within the Geometry Kernel. All Geometry Kernel calls can be called with the STEP instance handle also,
		///		  however most correct would be to get and use the Geometry Kernel handle.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "owlBuildInstanceInContextMT")]
		public static extern Int64 owlBuildInstanceInContextMT(int_t instanceBase, int_t instanceContext, int_t model);

		/// <summary>
		///		engiInstanceUsesSegmentation                            (https://rdf.bg/ifcdoc/index.html?topic=engiInstanceUsesSegmentation&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiInstanceUsesSegmentation")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool engiInstanceUsesSegmentation(int_t instance);

		/// <summary>
		///		owlBuildInstances                                       (https://rdf.bg/ifcdoc/index.html?topic=owlBuildInstances&lang=CS64)
		///
		///	deprecated, if you use this call, please contact us
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "owlBuildInstances")]
		public static extern void owlBuildInstances(int_t model, int_t instance, out Int64 owlInstanceComplete, out Int64 owlInstanceSolids, out Int64 owlInstanceVoids);

		/// <summary>
		///		owlGetMappedItem                                        (https://rdf.bg/ifcdoc/index.html?topic=owlGetMappedItem&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "owlGetMappedItem")]
		public static extern void owlGetMappedItem(int_t model, int_t instance, out Int64 owlInstance, out double transformationMatrix);

		/// <summary>
		///		getInstanceDerivedPropertiesInModelling                 (https://rdf.bg/ifcdoc/index.html?topic=getInstanceDerivedPropertiesInModelling&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getInstanceDerivedPropertiesInModelling")]
		public static extern int_t getInstanceDerivedPropertiesInModelling(int_t model, int_t instance, out double height, out double width, out double thickness);

		/// <summary>
		///		getInstanceDerivedBoundingBox                           (https://rdf.bg/ifcdoc/index.html?topic=getInstanceDerivedBoundingBox&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getInstanceDerivedBoundingBox")]
		public static extern int_t getInstanceDerivedBoundingBox(int_t model, int_t instance, out double Ox, out double Oy, out double Oz, out double Vx, out double Vy, out double Vz);

		/// <summary>
		///		getInstanceTransformationMatrix                         (https://rdf.bg/ifcdoc/index.html?topic=getInstanceTransformationMatrix&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getInstanceTransformationMatrix")]
		public static extern int_t getInstanceTransformationMatrix(int_t model, int_t instance, out double _11, out double _12, out double _13, out double _14, out double _21, out double _22, out double _23, out double _24, out double _31, out double _32, out double _33, out double _34, out double _41, out double _42, out double _43, out double _44);

		/// <summary>
		///		getInstanceDerivedTransformationMatrix                  (https://rdf.bg/ifcdoc/index.html?topic=getInstanceDerivedTransformationMatrix&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getInstanceDerivedTransformationMatrix")]
		public static extern int_t getInstanceDerivedTransformationMatrix(int_t model, int_t instance, out double _11, out double _12, out double _13, out double _14, out double _21, out double _22, out double _23, out double _24, out double _31, out double _32, out double _33, out double _34, out double _41, out double _42, out double _43, out double _44);

		/// <summary>
		///		internalGetBoundingBox                                  (https://rdf.bg/ifcdoc/index.html?topic=internalGetBoundingBox&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "internalGetBoundingBox")]
		public static extern int_t internalGetBoundingBox(int_t model, int_t instance);

		/// <summary>
		///		internalGetCenter                                       (https://rdf.bg/ifcdoc/index.html?topic=internalGetCenter&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "internalGetCenter")]
		public static extern int_t internalGetCenter(int_t model, int_t instance);

		/// <summary>
		///		getRootAxis2Placement                                   (https://rdf.bg/ifcdoc/index.html?topic=getRootAxis2Placement&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getRootAxis2Placement")]
		public static extern int_t getRootAxis2Placement(int_t model, [param: MarshalAs(UnmanagedType.U1)] bool exclusiveIfHasGeometry);

		/// <summary>
		///		getGlobalPlacement                                      (https://rdf.bg/ifcdoc/index.html?topic=getGlobalPlacement&lang=CS64)
		///
		///	The call getGlobalPlacement is meant to be used together with setGlobalPlacement(..) and allows you to get and adjust the placement of a model.
		///	This is all done semantically, i.e. it can be seen as a derived call representing a small SDAI function adjust (in case of set) the
		///	origin of a model. 
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getGlobalPlacement")]
		public static extern int_t getGlobalPlacement(int_t model, out double origin);

		[DllImport(libifcengine, EntryPoint = "getGlobalPlacement")]
		public static extern int_t getGlobalPlacement(int_t model, [Out] double[] origin);

		/// <summary>
		///		setGlobalPlacement                                      (https://rdf.bg/ifcdoc/index.html?topic=setGlobalPlacement&lang=CS64)
		///
		///	The call setGlobalPlacement allows you to adjust the placement of a model.
		///	This is all done semantically, i.e. it can be seen as a derived call representing a small SDAI function adjust the origin of a model. 
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "setGlobalPlacement")]
		public static extern int_t setGlobalPlacement(int_t model, ref double origin, [param: MarshalAs(UnmanagedType.U1)] bool includeRotation);

		[DllImport(libifcengine, EntryPoint = "setGlobalPlacement")]
		public static extern int_t setGlobalPlacement(int_t model, double[] origin, [param: MarshalAs(UnmanagedType.U1)] bool includeRotation);

		/// <summary>
		///		getTimeStamp                                            (https://rdf.bg/ifcdoc/index.html?topic=getTimeStamp&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getTimeStamp")]
		public static extern int_t getTimeStamp(int_t model);

		/// <summary>
		///		setInstanceReference                                    (https://rdf.bg/ifcdoc/index.html?topic=setInstanceReference&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "setInstanceReference")]
		public static extern int_t setInstanceReference(int_t instance, int_t value);

		/// <summary>
		///		getInstanceReference                                    (https://rdf.bg/ifcdoc/index.html?topic=getInstanceReference&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getInstanceReference")]
		public static extern int_t getInstanceReference(int_t instance);

		/// <summary>
		///		inferenceInstance                                       (https://rdf.bg/ifcdoc/index.html?topic=inferenceInstance&lang=CS64)
		///
		///	This call allows certain constructs to complete implicitly already available data.
		///	Specifically for IFC4.3 and higher calls using the instances of the following entities are supported:
		///		IfcAlignment	   => in case business logic is defined and not geometrically representation is available yet
		///							  the geometrical representation will be constructed on the fly, i.e.
		///							  an IfcCompositeCurve with IfcCurveSegment instances for the horizontal alignment 
		///							  an IfcGradientCurve with IfcCurveSegment instances for the vertical alignment 
		///							  an IfcSegmentedReferenceCurve with IfcCurveSegment instances for the cant alignment
		///		IfcLinearPlacement => in case CartesianPosition is empty the internally calculated matrix will be
		///							  represented as an IfcAxis2Placement
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "inferenceInstance")]
		public static extern int_t inferenceInstance(int_t instance);

		/// <summary>
		///		sdaiValidateSchemaInstance                              (https://rdf.bg/ifcdoc/index.html?topic=sdaiValidateSchemaInstance&lang=CS64)
		///
		///	...
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiValidateSchemaInstance")]
		public static extern int_t sdaiValidateSchemaInstance(int_t instance);

		//
		//  Deprecated API Calls (GENERIC)
		//

		/// <summary>
		///		engiGetAggrUnknownElement                               (https://rdf.bg/ifcdoc/index.html?topic=engiGetAggrUnknownElement&lang=CS64)
		///
		///	This call is deprecated, please use engiGetAggrType, the index is irrelevant.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAggrUnknownElement")]
		public static extern int_t engiGetAggrUnknownElement(int_t aggregate, int_t elementIndex, out int_t valueType, [param: MarshalAs(UnmanagedType.U1)] out bool value);

		[DllImport(libifcengine, EntryPoint = "engiGetAggrUnknownElement")]
		public static extern int_t engiGetAggrUnknownElement(int_t aggregate, int_t elementIndex, out int_t valueType, out int_t value);

		[DllImport(libifcengine, EntryPoint = "engiGetAggrUnknownElement")]
		public static extern int_t engiGetAggrUnknownElement(int_t aggregate, int_t elementIndex, out int_t valueType, out double value);

		[DllImport(libifcengine, EntryPoint = "engiGetAggrUnknownElement")]
		public static extern int_t engiGetAggrUnknownElement(int_t aggregate, int_t elementIndex, out int_t valueType, out IntPtr value);

		/// <summary>
		///		engiGetEntityAttributeByIndex                           (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityAttributeByIndex&lang=CS64)
		///
		///	Return attribute definition from attribute index.
		///
		///	This call is deprecated, use SdaiAttr or attribute name as primary data and engiGetEntityAttributePosition.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityAttributeByIndex")]
		public static extern int_t engiGetEntityAttributeByIndex(int_t entity, int_t index, [param: MarshalAs(UnmanagedType.U1)] bool countedWithParents, [param: MarshalAs(UnmanagedType.U1)] bool countedWithInverse);

		/// <summary>
		///		iterateOverProperties                                   (https://rdf.bg/ifcdoc/index.html?topic=iterateOverProperties&lang=CS64)
		///
		///	This function iterated over all available attributes of a specific given entity.
		///	This call is typically used in combination with iterateOverInstances(..).
		///
		///	This call is deprecated, use engiGetEntityAttributeByIterator.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "iterateOverProperties")]
		public static extern int_t iterateOverProperties(int_t entity, int_t index);

		/// <summary>
		///		engiGetEntityAttributeIndex                             (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityAttributeIndex&lang=CS64)
		///
		///	This call is deprecated, use engiGetEntityAttributePosition.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityAttributeIndex")]
		public static extern int_t engiGetEntityAttributeIndex(int_t entity, string attributeName);

		[DllImport(libifcengine, EntryPoint = "engiGetEntityAttributeIndex")]
		public static extern int_t engiGetEntityAttributeIndex(int_t entity, byte[] attributeName);

		/// <summary>
		///		engiGetEntityAttributeIndexEx                           (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityAttributeIndexEx&lang=CS64)
		///
		///	This call is deprecated, use engiGetEntityAttributePosition.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityAttributeIndexEx")]
		public static extern int_t engiGetEntityAttributeIndexEx(int_t entity, string attributeName, [param: MarshalAs(UnmanagedType.U1)] bool countedWithParents, [param: MarshalAs(UnmanagedType.U1)] bool countedWithInverse);

		[DllImport(libifcengine, EntryPoint = "engiGetEntityAttributeIndexEx")]
		public static extern int_t engiGetEntityAttributeIndexEx(int_t entity, byte[] attributeName, [param: MarshalAs(UnmanagedType.U1)] bool countedWithParents, [param: MarshalAs(UnmanagedType.U1)] bool countedWithInverse);

		/// <summary>
		///		engiGetEntityArgumentName                               (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityArgumentName&lang=CS64)
		///
		///	This call is deprecated, use engiGetEntityAttributeByIterator, engiGetAttrName.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityArgumentName")]
		public static extern IntPtr engiGetEntityArgumentName(int_t entity, int_t index, int_t valueType, out IntPtr attributeName);

		/// <summary>
		///		engiGetEntityArgumentType                               (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityArgumentType&lang=CS64)
		///
		///	This call is deprecated, use engiGetEntityAttributeByIterator, engiGetAttrType.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityArgumentType")]
		public static extern void engiGetEntityArgumentType(int_t entity, int_t index, out int_t attributeType);

		/// <summary>
		///		engiGetAttrOptional                                     (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrOptional&lang=CS64)
		///
		///	This call is deprecated, please use call engiIsAttrOptional(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrOptional")]
		public static extern int_t engiGetAttrOptional(int_t attribute);

		/// <summary>
		///		engiGetAttrOptionalBN                                   (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrOptionalBN&lang=CS64)
		///
		///	This call is deprecated, please use call engiIsAttrOptionalBN(..) instead.
		///
		///	Technically engiGetAttrOptionalBN will transform into the following call
		///		engiGetAttrOptional(
		///				sdaiGetAttrDefinition(
		///						entity,
		///						attributeName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrOptionalBN")]
		public static extern int_t engiGetAttrOptionalBN(int_t entity, string attributeName);

		[DllImport(libifcengine, EntryPoint = "engiGetAttrOptionalBN")]
		public static extern int_t engiGetAttrOptionalBN(int_t entity, byte[] attributeName);

		/// <summary>
		///		engiGetAttrInverse                                      (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrInverse&lang=CS64)
		///
		///	This call is deprecated, please use call engiIsAttrInverse(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrInverse")]
		public static extern int_t engiGetAttrInverse(int_t attribute);

		/// <summary>
		///		engiGetAttrInverseBN                                    (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrInverseBN&lang=CS64)
		///
		///	This call is deprecated, please use call engiIsAttrInverseBN(..) instead.
		///
		///	Technically engiGetAttrInverseBN will transform into the following call
		///		engiGetAttrInverse(
		///				sdaiGetAttrDefinition(
		///						entity,
		///						attributeName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrInverseBN")]
		public static extern int_t engiGetAttrInverseBN(int_t entity, string attributeName);

		[DllImport(libifcengine, EntryPoint = "engiGetAttrInverseBN")]
		public static extern int_t engiGetAttrInverseBN(int_t entity, byte[] attributeName);

		/// <summary>
		///		engiAttrIsInverse                                       (https://rdf.bg/ifcdoc/index.html?topic=engiAttrIsInverse&lang=CS64)
		///
		///	This call is deprecated, please use call engiIsAttrInverse(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiAttrIsInverse")]
		public static extern int_t engiAttrIsInverse(int_t attribute);

		/// <summary>
		///		engiGetAttrDomain                                       (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrDomain&lang=CS64)
		///
		///	This call is deprecated, please use call engiGetAttrDomainName(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrDomain")]
		public static extern IntPtr engiGetAttrDomain(int_t attribute, out IntPtr domainName);

		/// <summary>
		///		engiGetAttrDomainBN                                     (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrDomainBN&lang=CS64)
		///
		///	This call is deprecated, please use call engiGetAttrDomainNameBN(..) instead.
		///
		///	Technically engiGetAttrDomainBN will transform into the following call
		///		engiGetAttrDomain(
		///				sdaiGetAttrDefinition(
		///						entity,
		///						attributeName
		///					),
		///				domainName
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrDomainBN")]
		public static extern IntPtr engiGetAttrDomainBN(int_t entity, string attributeName, out IntPtr domainName);

		[DllImport(libifcengine, EntryPoint = "engiGetAttrDomainBN")]
		public static extern IntPtr engiGetAttrDomainBN(int_t entity, byte[] attributeName, out IntPtr domainName);

		/// <summary>
		///		engiGetEntityIsAbstract                                 (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityIsAbstract&lang=CS64)
		///
		///	This call is deprecated, please use call engiIsEntityAbstract(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityIsAbstract")]
		public static extern int_t engiGetEntityIsAbstract(int_t entity);

		/// <summary>
		///		engiGetEntityIsAbstractBN                               (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityIsAbstractBN&lang=CS64)
		///
		///	This call is deprecated, please use call engiIsEntityAbstractBN(..) instead.
		///
		///	Technically engiGetEntityIsAbstractBN will transform into the following call
		///		engiGetEntityIsAbstract(
		///				sdaiGetEntity(
		///						model,
		///						entityName
		///					)
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityIsAbstractBN")]
		public static extern int_t engiGetEntityIsAbstractBN(int_t model, string entityName);

		[DllImport(libifcengine, EntryPoint = "engiGetEntityIsAbstractBN")]
		public static extern int_t engiGetEntityIsAbstractBN(int_t model, byte[] entityName);

		/// <summary>
		///		engiGetAttributeTraits                                  (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttributeTraits&lang=CS64)
		///
		///	This call is deprecated, please use call engiGetAttrTraits(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttributeTraits")]
		public static extern void engiGetAttributeTraits(int_t attribute, out IntPtr name, out int_t definingEntity, [param: MarshalAs(UnmanagedType.U1)] out bool isExplicit, [param: MarshalAs(UnmanagedType.U1)] out bool isInverse, out enum_express_data_type attrType, out int_t domainEntity, out int_t aggregationDefinition, [param: MarshalAs(UnmanagedType.U1)] out bool isOptional);

		/// <summary>
		///		engiGetEntityNoArguments                                (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityNoArguments&lang=CS64)
		///
		///	This call is deprecated, please use call engiGetEntityNoAttributes(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityNoArguments")]
		public static extern int_t engiGetEntityNoArguments(int_t entity);

		/// <summary>
		///		engiGetArgumentType                                     (https://rdf.bg/ifcdoc/index.html?topic=engiGetArgumentType&lang=CS64)
		///
		///	This call is deprecated, please use call engiGetAttrType(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetArgumentType")]
		public static extern int_t engiGetArgumentType(int_t attribute);

		/// <summary>
		///		engiGetAttributeType                                    (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttributeType&lang=CS64)
		///
		///	This call is deprecated, please use call engiGetAttrType(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttributeType")]
		public static extern int_t engiGetAttributeType(int_t attribute);

		/// <summary>
		///		engiGetEntityArgumentIndex                              (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityArgumentIndex&lang=CS64)
		///
		///	This call is deprecated, use engiGetEntityAttributePosition instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityArgumentIndex")]
		public static extern int_t engiGetEntityArgumentIndex(int_t entity, string argumentName);

		[DllImport(libifcengine, EntryPoint = "engiGetEntityArgumentIndex")]
		public static extern int_t engiGetEntityArgumentIndex(int_t entity, byte[] argumentName);

		/// <summary>
		///		engiGetAggrElement                                      (https://rdf.bg/ifcdoc/index.html?topic=engiGetAggrElement&lang=CS64)
		///
		///	This call is deprecated, please use call sdaiGetAggrByIndex(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAggrElement")]
		public static extern int_t engiGetAggrElement(int_t aggregate, int_t index, int_t valueType, [param: MarshalAs(UnmanagedType.U1)] out bool value);

		[DllImport(libifcengine, EntryPoint = "engiGetAggrElement")]
		public static extern int_t engiGetAggrElement(int_t aggregate, int_t index, int_t valueType, out int_t value);

		[DllImport(libifcengine, EntryPoint = "engiGetAggrElement")]
		public static extern int_t engiGetAggrElement(int_t aggregate, int_t index, int_t valueType, out double value);

		[DllImport(libifcengine, EntryPoint = "engiGetAggrElement")]
		public static extern int_t engiGetAggrElement(int_t aggregate, int_t index, int_t valueType, out IntPtr value);

		public static int_t engiGetAggrElement(int_t aggregate, int_t index, int_t valueType, out string value)
		{
			value = string.Empty;
			valueType = getStringType(valueType);
			if (valueType != 0)
			{
				IntPtr ptr = IntPtr.Zero;
				var ret = engiGetAggrElement(aggregate, index, valueType, out ptr);
				if (ret != 0 && ptr != IntPtr.Zero)
				{
					value = marshalPtrToString(valueType, ptr) ?? string.Empty;
					return ret;
				}
			}
			return 0;
		}

		/// <summary>
		///		engiGetEntityArgument                                   (https://rdf.bg/ifcdoc/index.html?topic=engiGetEntityArgument&lang=CS64)
		///
		///	This call is deprecated, please use call sdaiGetAttrDefinition(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetEntityArgument")]
		public static extern int_t engiGetEntityArgument(int_t entity, string argumentName);

		[DllImport(libifcengine, EntryPoint = "engiGetEntityArgument")]
		public static extern int_t engiGetEntityArgument(int_t entity, byte[] argumentName);

		/// <summary>
		///		sdaiGetADBTypePathx                                     (https://rdf.bg/ifcdoc/index.html?topic=sdaiGetADBTypePathx&lang=CS64)
		///
		///	This call is deprecated, please use call sdaiGetADBTypePath(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiGetADBTypePathx")]
		public static extern IntPtr sdaiGetADBTypePathx(int_t ADB, int_t typeNameNumber, out IntPtr path);

		public static string sdaiGetADBTypePathx(int_t ADB, int_t typeNameNumber)
		{
			IntPtr path = IntPtr.Zero;

			sdaiGetADBTypePathx(ADB, typeNameNumber, out path);

			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(path) ?? string.Empty;
		}

		/// <summary>
		///		xxxxOpenModelByStream                                   (https://rdf.bg/ifcdoc/index.html?topic=xxxxOpenModelByStream&lang=CS64)
		///
		///	This call is deprecated, please use call engiOpenModelByStream(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "xxxxOpenModelByStream")]
		public static extern int_t xxxxOpenModelByStream(int_t repository, [MarshalAs(UnmanagedType.FunctionPtr)] ReadCallBackFunction callback, string schemaName);

		[DllImport(libifcengine, EntryPoint = "xxxxOpenModelByStream")]
		public static extern int_t xxxxOpenModelByStream(int_t repository, [MarshalAs(UnmanagedType.FunctionPtr)] ReadCallBackFunction callback, byte[] schemaName);

		/// <summary>
		///		sdaiplusGetAggregationType                              (https://rdf.bg/ifcdoc/index.html?topic=sdaiplusGetAggregationType&lang=CS64)
		///
		///	This call is deprecated, please use call engiGetAttrType(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "sdaiplusGetAggregationType")]
		public static extern int_t sdaiplusGetAggregationType(int_t instance, int_t aggregate);

		/// <summary>
		///		xxxxGetAttrType                                         (https://rdf.bg/ifcdoc/index.html?topic=xxxxGetAttrType&lang=CS64)
		///
		///	This call is deprecated, please use call engiGetAttrType(..) instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "xxxxGetAttrType")]
		public static extern int_t xxxxGetAttrType(int_t instance, int_t attribute, out IntPtr attributeType);

		/// <summary>
		///		xxxxGetAttrTypeBN                                       (https://rdf.bg/ifcdoc/index.html?topic=xxxxGetAttrTypeBN&lang=CS64)
		///
		///	This call is deprecated, please use calls engiGetAttrTypeBN(..) instead.
		///
		///	Technically it will transform into the following call
		///		xxxxGetAttrType(
		///				instance,
		///				sdaiGetAttrDefinition(
		///						sdaiGetInstanceType(
		///								instance
		///							),
		///						attributeName
		///					),
		///				attributeType
		///			);
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "xxxxGetAttrTypeBN")]
		public static extern int_t xxxxGetAttrTypeBN(int_t instance, string attributeName, out IntPtr attributeType);

		[DllImport(libifcengine, EntryPoint = "xxxxGetAttrTypeBN")]
		public static extern int_t xxxxGetAttrTypeBN(int_t instance, byte[] attributeName, out IntPtr attributeType);

		/// <summary>
		///		GetSPFFHeaderItemUnicode                                (https://rdf.bg/ifcdoc/index.html?topic=GetSPFFHeaderItemUnicode&lang=CS64)
		///
		///	This call is deprecated, please use call GetSPFFHeaderItem instead
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "GetSPFFHeaderItemUnicode")]
		public static extern int_t GetSPFFHeaderItemUnicode(int_t model, int_t itemIndex, int_t itemSubIndex, byte[] buffer, int_t bufferLength);

		/// <summary>
		///		engiGetAttrIndex                                        (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrIndex&lang=CS64)
		///
		///	This call works for non-complex entities and entities without multiple inheritance,
		///	it is advised not to use this call for other schemas.
		///
		///	This call is deprecated, use call engiGetEntityAttributePosition instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrIndex")]
		public static extern int_t engiGetAttrIndex(int_t attribute);

		/// <summary>
		///		engiGetAttrIndexBN                                      (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrIndexBN&lang=CS64)
		///
		///	This call works for non-complex entities and entities without multiple inheritance,
		///	it is advised not to use this call for other schemas.
		///
		///	Technically engiGetAttrIndexBN will transform into the following call
		///		engiGetAttrIndex(
		///				sdaiGetAttrDefinition(
		///						entity,
		///						attributeName
		///					)
		///			);
		///
		///	This call is deprecated, use call engiGetEntityAttributePosition instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrIndexBN")]
		public static extern int_t engiGetAttrIndexBN(int_t entity, string attributeName);

		[DllImport(libifcengine, EntryPoint = "engiGetAttrIndexBN")]
		public static extern int_t engiGetAttrIndexBN(int_t entity, byte[] attributeName);

		/// <summary>
		///		engiGetAttrIndexEx                                      (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrIndexEx&lang=CS64)
		///
		///	This call works for non-complex entities and entities without multiple inheritance,
		///	it is advised not to use this call for other schemas.
		///
		///	This call is deprecated, use call engiGetEntityAttributePosition instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrIndexEx")]
		public static extern int_t engiGetAttrIndexEx(int_t attribute, [param: MarshalAs(UnmanagedType.U1)] bool countedWithParents, [param: MarshalAs(UnmanagedType.U1)] bool countedWithInverse);

		/// <summary>
		///		engiGetAttrIndexExBN                                    (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrIndexExBN&lang=CS64)
		///
		///	This call works for non-complex entities and entities without multiple inheritance,
		///	it is advised not to use this call for other schemas.
		///
		///	Technically engiGetAttrIndexExBN will transform into the following call
		///		engiGetAttrIndexEx(
		///				sdaiGetAttrDefinition(
		///						entity,
		///						attributeName
		///					),
		///				countedWithParents,
		///				countedWithInverse
		///			);
		///
		///	This call is deprecated, use call engiGetEntityAttributePosition instead.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrIndexExBN")]
		public static extern int_t engiGetAttrIndexExBN(int_t entity, string attributeName, [param: MarshalAs(UnmanagedType.U1)] bool countedWithParents, [param: MarshalAs(UnmanagedType.U1)] bool countedWithInverse);

		[DllImport(libifcengine, EntryPoint = "engiGetAttrIndexExBN")]
		public static extern int_t engiGetAttrIndexExBN(int_t entity, byte[] attributeName, [param: MarshalAs(UnmanagedType.U1)] bool countedWithParents, [param: MarshalAs(UnmanagedType.U1)] bool countedWithInverse);

		/// <summary>
		///		engiGetAttrNameByIndex                                  (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrNameByIndex&lang=CS64)
		///
		///	This call can be used to retrieve the name of the n-th argument of the given entity. Arguments of parent entities are included in the index. Both explicit and inverse attributes are included.
		///
		///	This call is deprecated, use SdaiAttr or attribute name as primary data and engiGetEntityAttributePosition.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrNameByIndex")]
		public static extern IntPtr engiGetAttrNameByIndex(int_t entity, int_t index, int_t valueType, out IntPtr attributeName);

		public static string engiGetAttrNameByIndex(int_t entity, int_t index)
		{
			IntPtr attributeName = IntPtr.Zero;

			engiGetAttrNameByIndex(entity, index, sdaiSTRING, out attributeName);

			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(attributeName) ?? string.Empty;
		}

		/// <summary>
		///		engiGetAttrTypeByIndex                                  (https://rdf.bg/ifcdoc/index.html?topic=engiGetAttrTypeByIndex&lang=CS64)
		///
		///	This call can be used to retrieve the type of the n-th argument of the given entity. In case of a select argument no relevant information is given by this call as it depends on the instance.
		///	Arguments of parent entities are included in the index. Both explicit and inverse attributes are included.
		///
		///	This call is deprecated, use engiGetEntityAttributePosition, engiGetEntityAttributeByIterator, engiGetAttrType.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "engiGetAttrTypeByIndex")]
		public static extern void engiGetAttrTypeByIndex(int_t entity, int_t index, out int_t attributeType);

		/// <summary>
		///		xxxxGetAttrNameByIndex                                  (https://rdf.bg/ifcdoc/index.html?topic=xxxxGetAttrNameByIndex&lang=CS64)
		///
		///	This call is deprecated, use SdaiAttr or attribute name as primary data and engiGetEntityAttributePosition, engiGetEntityAttributeByIterator, engiGetAttrName.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "xxxxGetAttrNameByIndex")]
		public static extern IntPtr xxxxGetAttrNameByIndex(int_t instance, int_t index, out IntPtr name);

		//
		//  Validation
		//

		/// <summary>
		///		validateSetOptions                                      (https://rdf.bg/ifcdoc/index.html?topic=validateSetOptions&lang=CS64)
		///
		///	Allows to set a time limit in seconds, setting to 0 means no time limit.
		///	Allows to set a count limit, setting to 0 means no count limit.
		///	Allows to hide redundant issues.
		///
		///		bit 0:	(__KNOWN_ENTITY)					entity is defined in the schema
		///		bit 1:	(__NO_OF_ARGUMENTS)					number of arguments
		///		bit 2:	(__ARGUMENT_EXPRESS_TYPE)			argument value is correct entity, defined type or enumeration value
		///		bit 3:	(__ARGUMENT_PRIM_TYPE)				argument value has correct primitive type
		///		bit 4:	(__REQUIRED_ARGUMENTS)				non-optional arguments values are provided
		///		bit 5:	(__ARRGEGATION_EXPECTED)			aggregation is provided when expected
		///		bit 6:	(__AGGREGATION_NOT_EXPECTED)		aggregation is not used when not expected
		///		bit 7:	(__AGGREGATION_SIZE)				aggregation size
		///		bit 8:	(__AGGREGATION_UNIQUE)				elements in aggregations are unique when required
		///		bit 9:	(__COMPLEX_INSTANCE)				complex instances contains full parent chains
		///		bit 10:	(__REFERENCE_EXISTS)				referenced instance exists
		///		bit 11:	(__ABSTRACT_ENTITY)					abstract entity should not instantiate
		///		bit 12:	(__WHERE_RULE)						where-rule check
		///		bit 13:	(__UNIQUE_RULE)						unique-rule check
		///		bit 14:	(__STAR_USAGE)						* is used only for derived arguments
		///		bit 15:	(__CALL_ARGUMENT)					validateModel/validateInstance function argument should be model/instance
		///		bit 63:	(__INTERNAL_ERROR)					unspecified error
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateSetOptions")]
		public static extern void validateSetOptions(int_t timeLimitSeconds, int_t issueCntLimit, [param: MarshalAs(UnmanagedType.U1)] bool showEachIssueOnce, UInt64 issueTypes, UInt64 mask);

		/// <summary>
		///		validateGetOptions                                      (https://rdf.bg/ifcdoc/index.html?topic=validateGetOptions&lang=CS64)
		///
		///	Allows to get the time limit in seconds, value 0 means no time limit, input can be left to NULL if not relevant.
		///	Allows to get the count limit, value 0 means no count limit, input can be left to NULL if not relevant.
		///	Allows to get hide redundant issues, input can be left to NULL if not relevant.
		///	Return value is the issueTypes enabled according to the mask given.
		///
		///		bit 0:	(__KNOWN_ENTITY)					entity is defined in the schema
		///		bit 1:	(__NO_OF_ARGUMENTS)					number of arguments
		///		bit 2:	(__ARGUMENT_EXPRESS_TYPE)			argument value is correct entity, defined type or enumeration value
		///		bit 3:	(__ARGUMENT_PRIM_TYPE)				argument value has correct primitive type
		///		bit 4:	(__REQUIRED_ARGUMENTS)				non-optional arguments values are provided
		///		bit 5:	(__ARRGEGATION_EXPECTED)			aggregation is provided when expected
		///		bit 6:	(__AGGREGATION_NOT_EXPECTED)		aggregation is not used when not expected
		///		bit 7:	(__AGGREGATION_SIZE)				aggregation size
		///		bit 8:	(__AGGREGATION_UNIQUE)				elements in aggregations are unique when required
		///		bit 9:	(__COMPLEX_INSTANCE)				complex instances contains full parent chains
		///		bit 10:	(__REFERENCE_EXISTS)				referenced instance exists
		///		bit 11:	(__ABSTRACT_ENTITY)					abstract entity should not instantiate
		///		bit 12:	(__WHERE_RULE)						where-rule check
		///		bit 13:	(__UNIQUE_RULE)						unique-rule check
		///		bit 14:	(__STAR_USAGE)						* is used only for derived arguments
		///		bit 15:	(__CALL_ARGUMENT)					validateModel/validateInstance function argument should be model/instance
		///		bit 63:	(__INTERNAL_ERROR)					unspecified error
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateGetOptions")]
		public static extern UInt64 validateGetOptions(out int_t timeLimitSeconds, out int_t issueCntLimit, [param: MarshalAs(UnmanagedType.U1)] out bool showEachIssueOnce, UInt64 mask);

		/// <summary>
		///		validateModel                                           (https://rdf.bg/ifcdoc/index.html?topic=validateModel&lang=CS64)
		///
		///	Apply validation of a model
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateModel")]
		public static extern int_t validateModel(int_t model);

		/// <summary>
		///		validateInstance                                        (https://rdf.bg/ifcdoc/index.html?topic=validateInstance&lang=CS64)
		///
		///	Apply validation of an instance
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateInstance")]
		public static extern int_t validateInstance(int_t instance);

		/// <summary>
		///		validateFreeResults                                     (https://rdf.bg/ifcdoc/index.html?topic=validateFreeResults&lang=CS64)
		///
		///	Clean validation results
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateFreeResults")]
		public static extern void validateFreeResults(int_t results);

		/// <summary>
		///		validateGetFirstIssue                                   (https://rdf.bg/ifcdoc/index.html?topic=validateGetFirstIssue&lang=CS64)
		///
		///	Get first issue from validation results.
		///	If no issues inside validation results or validation results is NULL it will return NULL.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateGetFirstIssue")]
		public static extern int_t validateGetFirstIssue(int_t results);

		/// <summary>
		///		validateGetNextIssue                                    (https://rdf.bg/ifcdoc/index.html?topic=validateGetNextIssue&lang=CS64)
		///
		///	Get next issue based on a given issue.
		///	If no issues left or validation issue is NULL it will return NULL.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateGetNextIssue")]
		public static extern int_t validateGetNextIssue(int_t issue);

		/// <summary>
		///		validateGetStatus                                       (https://rdf.bg/ifcdoc/index.html?topic=validateGetStatus&lang=CS64)
		///
		///	Return value is the issueStatus (enum_validation_status):
		///
		///		value 0:	(__NONE)						no status set
		///		value 1:	(__COMPLETE_ALL)				all issues proceed
		///		value 2:	(__COMPLETE_NOT_ALL)			completed but some issues were excluded by option settings
		///		value 3:	(__TIME_EXCEED)					validation was finished because of reach time limit
		///		value 4:	(__COUNT_EXCEED)				validation was finished because of reach of issue's numbers limit
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateGetStatus")]
		public static extern enum_validation_status validateGetStatus(int_t results);

		/// <summary>
		///		validateGetIssueType                                    (https://rdf.bg/ifcdoc/index.html?topic=validateGetIssueType&lang=CS64)
		///
		///	Return value is the issueType (enum_validation_type):
		///
		///		bit 0:	(__KNOWN_ENTITY)					entity is defined in the schema
		///		bit 1:	(__NO_OF_ARGUMENTS)					number of arguments
		///		bit 2:	(__ARGUMENT_EXPRESS_TYPE)			argument value is correct entity, defined type or enumeration value
		///		bit 3:	(__ARGUMENT_PRIM_TYPE)				argument value has correct primitive type
		///		bit 4:	(__REQUIRED_ARGUMENTS)				non-optional arguments values are provided
		///		bit 5:	(__ARRGEGATION_EXPECTED)			aggregation is provided when expected
		///		bit 6:	(__AGGREGATION_NOT_EXPECTED)		aggregation is not used when not expected
		///		bit 7:	(__AGGREGATION_SIZE)				aggregation size
		///		bit 8:	(__AGGREGATION_UNIQUE)				elements in aggregations are unique when required
		///		bit 9:	(__COMPLEX_INSTANCE)				complex instances contains full parent chains
		///		bit 10:	(__REFERENCE_EXISTS)				referenced instance exists
		///		bit 11:	(__ABSTRACT_ENTITY)					abstract entity should not instantiate
		///		bit 12:	(__WHERE_RULE)						where-rule check
		///		bit 13:	(__UNIQUE_RULE)						unique-rule check
		///		bit 14:	(__STAR_USAGE)						* is used only for derived arguments
		///		bit 15:	(__CALL_ARGUMENT)					validateModel/validateInstance function argument should be model/instance
		///		bit 63:	(__INTERNAL_ERROR)					unspecified error
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateGetIssueType")]
		public static extern enum_validation_type validateGetIssueType(int_t issue);

		/// <summary>
		///		validateGetInstance                                     (https://rdf.bg/ifcdoc/index.html?topic=validateGetInstance&lang=CS64)
		///
		///	Returns the (first) instance related to the given issue.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateGetInstance")]
		public static extern int_t validateGetInstance(int_t issue);

		/// <summary>
		///		validateGetInstanceRelated                              (https://rdf.bg/ifcdoc/index.html?topic=validateGetInstanceRelated&lang=CS64)
		///
		///	Returns the second instance related to the given issue (if relevant).
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateGetInstanceRelated")]
		public static extern int_t validateGetInstanceRelated(int_t issue);

		/// <summary>
		///		validateGetEntity                                       (https://rdf.bg/ifcdoc/index.html?topic=validateGetEntity&lang=CS64)
		///
		///	Returns the entity handle related to the given issue (if relevant).
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateGetEntity")]
		public static extern int_t validateGetEntity(int_t issue);

		/// <summary>
		///		validateGetAttr                                         (https://rdf.bg/ifcdoc/index.html?topic=validateGetAttr&lang=CS64)
		///
		///	Returns the attribute handle related to the given issue (if relevant).
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateGetAttr")]
		public static extern int_t validateGetAttr(int_t issue);

		/// <summary>
		///		validateGetAggrLevel                                    (https://rdf.bg/ifcdoc/index.html?topic=validateGetAggrLevel&lang=CS64)
		///
		///	Specifies nesting level of aggregation or 0.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateGetAggrLevel")]
		public static extern int_t validateGetAggrLevel(int_t issue);

		/// <summary>
		///		validateGetAggrIndArray                                 (https://rdf.bg/ifcdoc/index.html?topic=validateGetAggrIndArray&lang=CS64)
		///
		///	Array of indices for each aggregation size is aggrLevel.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateGetAggrIndArray")]
		public static extern int_t validateGetAggrIndArray(int_t issue);

		/// <summary>
		///		validateGetIssueLevel                                   (https://rdf.bg/ifcdoc/index.html?topic=validateGetIssueLevel&lang=CS64)
		///
		///	Returns the issue level (i.e. severity of the issue) of the issue given as input.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateGetIssueLevel")]
		public static extern int_t validateGetIssueLevel(int_t issue);

		/// <summary>
		///		validateGetDescription                                  (https://rdf.bg/ifcdoc/index.html?topic=validateGetDescription&lang=CS64)
		///
		///	Returns the description text of the issue given as input.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "validateGetDescription")]
		public static extern IntPtr validateGetDescription(int_t issue);

		public static string validateGetDescriptionString(int_t issue)
		{
			IntPtr descr = validateGetDescription(issue);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(descr) ?? string.Empty;
		}

		//
		//  Deprecated API Calls (GEOMETRY)
		//

		/// <summary>
		///		initializeModellingInstance                             (https://rdf.bg/ifcdoc/index.html?topic=initializeModellingInstance&lang=CS64)
		///
		///	This call is deprecated, please use call CalculateInstance().
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "initializeModellingInstance")]
		public static extern int_t initializeModellingInstance(int_t model, out int_t noVertices, out int_t noIndices, double scale, int_t instance);

		/// <summary>
		///		finalizeModelling                                       (https://rdf.bg/ifcdoc/index.html?topic=finalizeModelling&lang=CS64)
		///
		///	This call is deprecated, please use call UpdateInstanceVertexBuffer() and UpdateInstanceIndexBuffer().
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "finalizeModelling")]
		public static extern int_t finalizeModelling(int_t model, out float vertices, out int_t indices, int_t FVF);

		/// <summary>
		///		getInstanceInModelling                                  (https://rdf.bg/ifcdoc/index.html?topic=getInstanceInModelling&lang=CS64)
		///
		///	This call is deprecated, there is no direct/easy replacement although the functionality is present. If you still use this call please contact RDF to find a solution together.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getInstanceInModelling")]
		public static extern int_t getInstanceInModelling(int_t model, int_t instance, int_t mode, out int_t startVertex, out int_t startIndex, out int_t primitiveCount);

		/// <summary>
		///		setVertexOffset                                         (https://rdf.bg/ifcdoc/index.html?topic=setVertexOffset&lang=CS64)
		///
		///	This call is deprecated, please use call SetVertexBufferOffset().
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "setVertexOffset")]
		public static extern void setVertexOffset(int_t model, double x, double y, double z);

		/// <summary>
		///		setFormat                                               (https://rdf.bg/ifcdoc/index.html?topic=setFormat&lang=CS64)
		///
		///	This call is deprecated, please use call SetFormat().
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "setFormat")]
		public static extern void setFormat(int_t model, int_t setting, int_t mask);

		/// <summary>
		///		getConceptualFaceCnt                                    (https://rdf.bg/ifcdoc/index.html?topic=getConceptualFaceCnt&lang=CS64)
		///
		///	This call is deprecated, please use call GetConceptualFaceCnt().
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getConceptualFaceCnt")]
		public static extern int_t getConceptualFaceCnt(int_t instance);

		/// <summary>
		///		getConceptualFaceEx                                     (https://rdf.bg/ifcdoc/index.html?topic=getConceptualFaceEx&lang=CS64)
		///
		///	This call is deprecated, please use call GetConceptualFaceEx().
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "getConceptualFaceEx")]
		public static extern int_t getConceptualFaceEx(int_t instance, int_t index, out int_t startIndexTriangles, out int_t noIndicesTriangles, out int_t startIndexLines, out int_t noIndicesLines, out int_t startIndexPoints, out int_t noIndicesPoints, out int_t startIndexFacePolygons, out int_t noIndicesFacePolygons, out int_t startIndexConceptualFacePolygons, out int_t noIndicesConceptualFacePolygons);

		/// <summary>
		///		createGeometryConversion                                (https://rdf.bg/ifcdoc/index.html?topic=createGeometryConversion&lang=CS64)
		///
		///	This call is deprecated, please use call owlBuildInstance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "createGeometryConversion")]
		public static extern void createGeometryConversion(int_t instance, out Int64 owlInstance);

		/// <summary>
		///		convertInstance                                         (https://rdf.bg/ifcdoc/index.html?topic=convertInstance&lang=CS64)
		///
		///	This call is deprecated, please use call owlBuildInstance.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "convertInstance")]
		public static extern void convertInstance(int_t instance);

		/// <summary>
		///		initializeModellingInstanceEx                           (https://rdf.bg/ifcdoc/index.html?topic=initializeModellingInstanceEx&lang=CS64)
		///
		///	This call is deprecated, please use call CalculateInstance().
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "initializeModellingInstanceEx")]
		public static extern int_t initializeModellingInstanceEx(int_t model, out int_t noVertices, out int_t noIndices, double scale, int_t instance, int_t instanceList);

		/// <summary>
		///		exportModellingAsOWL                                    (https://rdf.bg/ifcdoc/index.html?topic=exportModellingAsOWL&lang=CS64)
		///
		///	This call is deprecated, please contact us if you use this call.
		/// </summary>
		[DllImport(libifcengine, EntryPoint = "exportModellingAsOWL")]
		public static extern void exportModellingAsOWL(int_t model, string fileName);

		[DllImport(libifcengine, EntryPoint = "exportModellingAsOWL")]
		public static extern void exportModellingAsOWL(int_t model, byte[] fileName);

		/// <summary>
		/// 
		/// </summary>
		private static int_t getStringType(int_t valueType)
		{
			switch (valueType)
			{
				case sdaiSTRING:
				case sdaiUNICODE:
					return sdaiUNICODE;

				case sdaiEXPRESSSTRING:
				case sdaiENUM:
				case sdaiLOGICAL:
				case sdaiBINARY:
					return valueType;
			}
			return 0;
		}

		/// <summary>
		/// 
		/// </summary>
		private static string marshalPtrToString(int_t valueType, IntPtr ptr)
		{
			if (ptr == IntPtr.Zero)
			{
				return string.Empty;
			}

		    switch (valueType)
		    {
				case sdaiUNICODE:
					return Marshal.PtrToStringUni(ptr) ?? string.Empty;

				case sdaiEXPRESSSTRING:
					return Marshal.PtrToStringAnsi(ptr) ?? string.Empty;

				case sdaiENUM:
				case sdaiLOGICAL:
				case sdaiBINARY:
					{
						var unicode = getStringUnicode();
						if (unicode == 0)
							return Marshal.PtrToStringAnsi(ptr) ?? string.Empty;
						else if (unicode == 1 || unicode == 2)
							return Marshal.PtrToStringUni(ptr) ?? string.Empty;
					}
					break;
		    }
		    return string.Empty;
		}

		/// <summary>
		/// 
		/// </summary>
		private static byte[]? stringToBytes(int_t valueType, string value)
		{
			switch (valueType)
			{
                case sdaiUNICODE:
                    return Encoding.Unicode.GetBytes(value);

                case sdaiEXPRESSSTRING:
                    return Encoding.ASCII.GetBytes(value);

                case sdaiENUM:
                case sdaiLOGICAL:
                case sdaiBINARY:
                    {
                        var unicode = getStringUnicode();
                        if (unicode == 0)
                            return Encoding.ASCII.GetBytes (value);
                        else if (unicode == 1 || unicode == 2)
                            return Encoding.Unicode.GetBytes(value);
                    }
                    break;

            }
            return null;
		}
    }

	public class Engine
	{
		public const Int64 OBJECTPROPERTY_TYPE             = 1;
		public const Int64 DATATYPEPROPERTY_TYPE_BOOLEAN   = 2;
		public const Int64 DATATYPEPROPERTY_TYPE_CHAR      = 3;
		public const Int64 DATATYPEPROPERTY_TYPE_INTEGER   = 4;
		public const Int64 DATATYPEPROPERTY_TYPE_DOUBLE    = 5;
		public const Int64 DATATYPEPROPERTY_TYPE_BYTE      = 6;

		public const UInt64 flagbit0 = 1;               // 2^^0							 0000.0000..0000.0001
		public const UInt64 flagbit1 = 2;               // 2^^1							 0000.0000..0000.0010
		public const UInt64 flagbit2 = 4;               // 2^^2							 0000.0000..0000.0100
		public const UInt64 flagbit3 = 8;               // 2^^3							 0000.0000..0000.1000

		public const UInt64 flagbit4 = 16;              // 2^^4							 0000.0000..0001.0000
		public const UInt64 flagbit5 = 32;              // 2^^5							 0000.0000..0010.0000
		public const UInt64 flagbit6 = 64;              // 2^^6							 0000.0000..0100.0000
		public const UInt64 flagbit7 = 128;             // 2^^7							 0000.0000..1000.0000

		public const UInt64 flagbit8 = 256;             // 2^^8							 0000.0001..0000.0000
		public const UInt64 flagbit9 = 512;             // 2^^9							 0000.0010..0000.0000
		public const UInt64 flagbit10 = 1024;           // 2^^10						 0000.0100..0000.0000
		public const UInt64 flagbit11 = 2048;           // 2^^11						 0000.1000..0000.0000

		public const UInt64 flagbit12 = 4096;           // 2^^12						 0001.0000..0000.0000
		public const UInt64 flagbit13 = 8192;           // 2^^13						 0010.0000..0000.0000
		public const UInt64 flagbit14 = 16384;          // 2^^14						 0100.0000..0000.0000
		public const UInt64 flagbit15 = 32768;          // 2^^15						 1000.0000..0000.0000

		public const UInt64 flagbit16 = 65536;          // 2^^16   0000.0000..0000.0001  0000.0000..0000.0000
		public const UInt64 flagbit17 = 131072;         // 2^^17   0000.0000..0000.0010  0000.0000..0000.0000
		public const UInt64 flagbit18 = 262144;         // 2^^18   0000.0000..0000.0100  0000.0000..0000.0000
		public const UInt64 flagbit19 = 524288;         // 2^^19   0000.0000..0000.1000  0000.0000..0000.0000

		public const UInt64 flagbit20 = 1048576;        // 2^^20   0000.0000..0001.0000  0000.0000..0000.0000
		public const UInt64 flagbit21 = 2097152;        // 2^^21   0000.0000..0010.0000  0000.0000..0000.0000
		public const UInt64 flagbit22 = 4194304;        // 2^^22   0000.0000..0100.0000  0000.0000..0000.0000
		public const UInt64 flagbit23 = 8388608;        // 2^^23   0000.0000..1000.0000  0000.0000..0000.0000

		public const UInt64 flagbit24 = 16777216;       // 2^^24   0000.0001..0000.0000  0000.0000..0000.0000
		public const UInt64 flagbit25 = 33554432;       // 2^^25   0000.0010..0000.0000  0000.0000..0000.0000
		public const UInt64 flagbit26 = 67108864;       // 2^^26   0000.0100..0000.0000  0000.0000..0000.0000
		public const UInt64 flagbit27 = 134217728;      // 2^^27   0000.1000..0000.0000  0000.0000..0000.0000

		public const UInt64 flagbit28 = 268435456;      // 2^^28   0001.0000..0000.0000  0000.0000..0000.0000
		public const UInt64 flagbit29 = 536870912;      // 2^^29   0010.0000..0000.0000  0000.0000..0000.0000
		public const UInt64 flagbit30 = 1073741824;     // 2^^30   0100.0000..0000.0000  0000.0000..0000.0000
		public const UInt64 flagbit31 = 2147483648;		// 2^^31   1000.0000..0000.0000  0000.0000..0000.0000

#if LINUX
		public const string libengine = @"libifcengine.so";		//	Linux shared library
#else
		public const string libengine = @"ifcengine.dll";		//	Windows DLL
#endif

		//
		//  Meta information API Calls
		//

		/// <summary>
		///		GetRevision                                             (https://rdf.bg/gkdoc/index.html?topic=GetRevision&lang=CS64)
		///
		///	Returns the revision number.
		///	The timeStamp is generated by the SVN system used during development.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetRevision")]
		public static extern Int64 GetRevision(out IntPtr timeStamp);

		public static Int64 GetRevision()
		{
			IntPtr timeStamp = IntPtr.Zero;
			return GetRevision(out timeStamp);
		}

		/// <summary>
		///		GetRevisionW                                            (https://rdf.bg/gkdoc/index.html?topic=GetRevisionW&lang=CS64)
		///
		///	Returns the revision number.
		///	The timeStamp is generated by the SVN system used during development.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetRevisionW")]
		public static extern Int64 GetRevisionW(out IntPtr timeStamp);

		public static Int64 GetRevisionW()
		{
			IntPtr timeStamp = IntPtr.Zero;
			return GetRevisionW(out timeStamp);
		}

		/// <summary>
		///		GetProtection                                           (https://rdf.bg/gkdoc/index.html?topic=GetProtection&lang=CS64)
		///
		///	This call is required to be called to enable the DLL to work if protection is active.
		///
		///	Returns the number of days (including this one) that this version is still active or 0 if no protection is embedded.
		///	In case no days are left and protection is active this call will return -1.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetProtection")]
		public static extern Int64 GetProtection();

		/// <summary>
		///		GetEnvironment                                          (https://rdf.bg/gkdoc/index.html?topic=GetEnvironment&lang=CS64)
		///
		///	Returns the revision number similar to the call GetRevision.
		///	The environment variables will show known environment variables
		///	and if they are set, for example environment variables ABC known
		///	and unset and DEF as well as GHI known and set:
		///		environmentVariables = "ABC:F;DEF:T;GHI:T"
		///	Development variables are depending on the build environment
		///	As an example in windows systems where Visual Studio is used:
		///		developmentVariables = "...."
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetEnvironment")]
		public static extern Int64 GetEnvironment(out IntPtr environmentVariables, out IntPtr developmentVariables);

		/// <summary>
		///		GetEnvironmentW                                         (https://rdf.bg/gkdoc/index.html?topic=GetEnvironmentW&lang=CS64)
		///
		///	Returns the revision number similar to the call GetRevision[W].
		///	The environment variables will show known environment variables
		///	and if they are set, for example environment variables ABC known
		///	and unset and DEF as well as GHI known and set:
		///		environmentVariables = "ABC:F;DEF:T;GHI:T"
		///	Development variables are depending on the build environment
		///	As an example in windows systems where Visual Studio is used:
		///		developmentVariables = "...."
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetEnvironmentW")]
		public static extern Int64 GetEnvironmentW(out IntPtr environmentVariables, out IntPtr developmentVariables);

		/// <summary>
		///		SetAssertionFile                                        (https://rdf.bg/gkdoc/index.html?topic=SetAssertionFile&lang=CS64)
		///
		///	This function sets the file location where internal assertions should be written to.
		///	If the file name is not set (default) many internal control procedures are not executed
		///	and the code will be faster.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetAssertionFile")]
		public static extern void SetAssertionFile(string fileName);

		[DllImport(libengine, EntryPoint = "SetAssertionFile")]
		public static extern void SetAssertionFile(byte[] fileName);

		/// <summary>
		///		SetAssertionFileW                                       (https://rdf.bg/gkdoc/index.html?topic=SetAssertionFileW&lang=CS64)
		///
		///	This function sets the file location where internal assertions should be written to.
		///	If the file name is not set (default) many internal control procedures are not executed
		///	and the code will be faster.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetAssertionFileW")]
		public static extern void SetAssertionFileW(string fileName);

		[DllImport(libengine, EntryPoint = "SetAssertionFileW")]
		public static extern void SetAssertionFileW(byte[] fileName);

		/// <summary>
		///		GetAssertionFile                                        (https://rdf.bg/gkdoc/index.html?topic=GetAssertionFile&lang=CS64)
		///
		///	This function gets the file location as stored/set internally where internal assertions should be written to.
		///	It works independent if the file location is set through SetAssertionFile() or SetAssertionFileW().
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetAssertionFile")]
		public static extern IntPtr GetAssertionFile(out IntPtr fileName);

		public static string GetAssertionFile()
		{
			IntPtr fileName = IntPtr.Zero;
			GetAssertionFile(out fileName);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(fileName) ?? string.Empty;
		}

		/// <summary>
		///		GetAssertionFileW                                       (https://rdf.bg/gkdoc/index.html?topic=GetAssertionFileW&lang=CS64)
		///
		///	This function gets the file location as stored/set internally where internal assertions should be written to.
		///	It works independent if the file location is set through SetAssertionFile() or SetAssertionFileW().
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetAssertionFileW")]
		public static extern IntPtr GetAssertionFileW(out IntPtr fileName);

		public static string GetAssertionFileW()
		{
			IntPtr fileName = IntPtr.Zero;
			GetAssertionFileW(out fileName);
			return System.Runtime.InteropServices.Marshal.PtrToStringUni(fileName) ?? string.Empty;
		}

		/// <summary>
		///		SetCharacterSerialization                               (https://rdf.bg/gkdoc/index.html?topic=SetCharacterSerialization&lang=CS64)
		///
		///	This call defines how characters for names, strings will be serialized and how
		///	they are expected to be serialized. An exception are the Open/Import/Save calls,
		///	these calls have a fixed way of serialization of path/file names.
		///
		///	If the encoding value is non-zero the following values are possible (if zero encoding is kept as defined)
		///		 32 [default]	encoding ignored
		///		 64				encoding Windows 1250
		///		 65				encoding Windows 1251
		///		 66				encoding Windows 1252
		///		 67				encoding Windows 1253
		///		 68				encoding Windows 1254
		///		 69				encoding Windows 1255
		///		 70				encoding Windows 1256
		///		 71				encoding Windows 1257
		///		 72				encoding Windows 1258
		///		128				encoding ISO8859 1
		///		129				encoding ISO8859 2
		///		130				encoding ISO8859 3
		///		131				encoding ISO8859 4
		///		132				encoding ISO8859 5
		///		133				encoding ISO8859 6
		///		134				encoding ISO8859 7
		///		135				encoding ISO8859 8
		///		136				encoding ISO8859 9
		///		137				encoding ISO8859 10
		///		138				encoding ISO8859 11
		///						encoding ISO8859 12 => does not exist
		///		140				encoding ISO8859 13
		///		141				encoding ISO8859 14
		///		142				encoding ISO8859 15
		///		143				encoding ISO8859 16
		///		160				encoding MACINTOSH CENTRAL EUROPEAN
		///		192				encoding SHIFT JIS X 213
		///
		///	The wcharBitSizeOverride value overrides the OS based size of wchar_t, the following values can be applied:
		///		0			wcharBitSizeOverride is ignored, override is not changed
		///		16			wchar_t interpreted as being 2 bytes wide (size of wchar_t in bits)
		///		32			wchar_t interpreted as being 4 bytes wide (size of wchar_t in bits)
		///		Any other value will reset the override and wchar_t will follow the OS based size of wchar_t
		///	Note: this setting is independent from the model, this call can also be called without a model defined.
		///
		///	The ascii value defines
		///		true [default]	8 bit serialization (size of char returned in bits)
		///		false			16/32 bit serialization (depending on the operating system, i.e. sizeof of wchar_t returned in number of bits)
		///	Note: this setting is model-dependent and requires a model present to have any effect.
		///
		///	The return value is the size of a single character in bits, i.e. 1 byte is 8 bits, the value for a wchar_t can be 16 or 32 depending on settings and operating system
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetCharacterSerialization")]
		public static extern Int64 SetCharacterSerialization(Int64 model, Int64 encoding, Int64 wcharBitSizeOverride, [param: MarshalAs(UnmanagedType.U1)] bool ascii);

		/// <summary>
		///		GetCharacterSerialization                               (https://rdf.bg/gkdoc/index.html?topic=GetCharacterSerialization&lang=CS64)
		///
		///	This call retrieves the values as set by 
		///
		///	The returns the size of a single character in bits, i.e. 1 byte is 8 bits, this can be 8, 16 or 32 depending on settings and operating system
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetCharacterSerialization")]
		public static extern Int64 GetCharacterSerialization(Int64 model, out Int64 encoding, [param: MarshalAs(UnmanagedType.U1)] out bool ascii);

		/// <summary>
		///		SetModellingStyle                                       (https://rdf.bg/gkdoc/index.html?topic=SetModellingStyle&lang=CS64)
		///
		///	This call sets the modelling style.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetModellingStyle")]
		public static extern void SetModellingStyle(Int64 model, UInt64 setting, UInt64 mask);

		/// <summary>
		///		GetModellingStyle                                       (https://rdf.bg/gkdoc/index.html?topic=GetModellingStyle&lang=CS64)
		///
		///	This call gets the modelling style.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetModellingStyle")]
		public static extern UInt64 GetModellingStyle(Int64 model, UInt64 mask);

		/// <summary>
		///		AbortModel                                              (https://rdf.bg/gkdoc/index.html?topic=AbortModel&lang=CS64)
		///
		///	This function abort running processes for a model. It can be used when a task takes more time than
		///	expected/available, or in case the requested results are not relevant anymore.
		/// </summary>
		[DllImport(libengine, EntryPoint = "AbortModel")]
		public static extern Int64 AbortModel(Int64 model, Int64 setting);

		/// <summary>
		///		GetSessionMetaInfo                                      (https://rdf.bg/gkdoc/index.html?topic=GetSessionMetaInfo&lang=CS64)
		///
		///	This function is meant for debugging purposes and return statistics during processing.
		///	The return value represents the number of active models within the session (or zero if the model was not recognized).
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetSessionMetaInfo")]
		public static extern Int64 GetSessionMetaInfo(out Int64 allocatedBlocks, out Int64 allocatedBytes, out Int64 nonUsedBlocks, out Int64 nonUsedBytes);

		/// <summary>
		///		GetModelMetaInfo                                        (https://rdf.bg/gkdoc/index.html?topic=GetModelMetaInfo&lang=CS64)
		///
		///	This function is meant for debugging purposes and return statistics during processing.
		///	The return value represents the number of active models within the session (or zero if the model was not recognized).
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetModelMetaInfo")]
		public static extern Int64 GetModelMetaInfo(Int64 model, out Int64 activeClasses, out Int64 removedClasses, out Int64 activeProperties, out Int64 removedProperties, out Int64 activeInstances, out Int64 removedInstances, out Int64 inactiveInstances);

		[DllImport(libengine, EntryPoint = "GetModelMetaInfo")]
		public static extern Int64 GetModelMetaInfo(Int64 model, out Int64 activeClasses, out Int64 removedClasses, out Int64 activeProperties, out Int64 removedProperties, IntPtr activeInstances, IntPtr removedInstances, IntPtr inactiveInstances);

		[DllImport(libengine, EntryPoint = "GetModelMetaInfo")]
		public static extern Int64 GetModelMetaInfo(Int64 model, out Int64 activeClasses, out Int64 removedClasses, IntPtr activeProperties, IntPtr removedProperties, out Int64 activeInstances, out Int64 removedInstances, out Int64 inactiveInstances);

		[DllImport(libengine, EntryPoint = "GetModelMetaInfo")]
		public static extern Int64 GetModelMetaInfo(Int64 model, out Int64 activeClasses, out Int64 removedClasses, IntPtr activeProperties, IntPtr removedProperties, IntPtr activeInstances, IntPtr removedInstances, IntPtr inactiveInstances);

		[DllImport(libengine, EntryPoint = "GetModelMetaInfo")]
		public static extern Int64 GetModelMetaInfo(Int64 model, IntPtr activeClasses, IntPtr removedClasses, out Int64 activeProperties, out Int64 removedProperties, out Int64 activeInstances, out Int64 removedInstances, out Int64 inactiveInstances);

		[DllImport(libengine, EntryPoint = "GetModelMetaInfo")]
		public static extern Int64 GetModelMetaInfo(Int64 model, IntPtr activeClasses, IntPtr removedClasses, out Int64 activeProperties, out Int64 removedProperties, IntPtr activeInstances, IntPtr removedInstances, IntPtr inactiveInstances);

		[DllImport(libengine, EntryPoint = "GetModelMetaInfo")]
		public static extern Int64 GetModelMetaInfo(Int64 model, IntPtr activeClasses, IntPtr removedClasses, IntPtr activeProperties, IntPtr removedProperties, out Int64 activeInstances, out Int64 removedInstances, out Int64 inactiveInstances);

		[DllImport(libengine, EntryPoint = "GetModelMetaInfo")]
		public static extern Int64 GetModelMetaInfo(Int64 model, IntPtr activeClasses, IntPtr removedClasses, IntPtr activeProperties, IntPtr removedProperties, IntPtr activeInstances, IntPtr removedInstances, IntPtr inactiveInstances);

		/// <summary>
		///		GetInstanceMetaInfo                                     (https://rdf.bg/gkdoc/index.html?topic=GetInstanceMetaInfo&lang=CS64)
		///
		///	This function is meant for debugging purposes and return statistics during processing.
		///	The return value represents the number of active instances within the model (or zero if the instance was not recognized).
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInstanceMetaInfo")]
		public static extern Int64 GetInstanceMetaInfo(Int64 owlInstance, out Int64 allocatedBlocks, out Int64 allocatedBytes);

		[DllImport(libengine, EntryPoint = "GetInstanceMetaInfo")]
		public static extern Int64 GetInstanceMetaInfo(Int64 owlInstance, out Int64 allocatedBlocks, IntPtr allocatedBytes);

		[DllImport(libengine, EntryPoint = "GetInstanceMetaInfo")]
		public static extern Int64 GetInstanceMetaInfo(Int64 owlInstance, IntPtr allocatedBlocks, out Int64 allocatedBytes);

		[DllImport(libengine, EntryPoint = "GetInstanceMetaInfo")]
		public static extern Int64 GetInstanceMetaInfo(Int64 owlInstance, IntPtr allocatedBlocks, IntPtr allocatedBytes);

		/// <summary>
		///		GetSmoothness                                           (https://rdf.bg/gkdoc/index.html?topic=GetSmoothness&lang=CS64)
		///
		///	This function returns the smoothness of a line or surface.
		///	In case the smoothness can be defined the degree will get assigned either
		///		0 - continuous curve/surface (i.e. degree 9)
		///		1 - the direction of the curve/surface is gradually changing (i.e. degree 1)
		///		2 - the change of direction of the curve/surface is gradually changing (i.e. degree 2)
		///	In return value of this function returns the dimension of the found smoothness:
		///		0 - smoothness could not be defined
		///		1 - found the smoothness of a curve
		///		2 - found the smoothness of a surface
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetSmoothness")]
		public static extern Int64 GetSmoothness(Int64 owlInstance, out Int64 degree);

		/// <summary>
		///		AddState                                                (https://rdf.bg/gkdoc/index.html?topic=AddState&lang=CS64)
		///
		///	This call will integrate the current state information into the model.
		///
		///	Model should be non-zero.
		///
		///	If owlInstance is given the state is only applied on the owlInstance and all its children.
		///	If owlInstance is zero the state is applied on all owlInstances within a model.
		/// </summary>
		[DllImport(libengine, EntryPoint = "AddState")]
		public static extern void AddState(Int64 model, Int64 owlInstance);

		/// <summary>
		///		GetModel                                                (https://rdf.bg/gkdoc/index.html?topic=GetModel&lang=CS64)
		///
		///	Returns model for any resource, i.e. class, property, instance
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetModel")]
		public static extern Int64 GetModel(Int64 rdfsResource);

		/// <summary>
		///		OrderedHandles                                          (https://rdf.bg/gkdoc/index.html?topic=OrderedHandles&lang=CS64)
		///
		///	This call can be used in two ways. The optional arguments classCnt,
		///	propertyCnt and instanceCnt can be used to get the total amount of active classes,
		///	properties and instances available within the model.
		///
		///	The setting and mask can be used to order the handles given for classes,
		///	properties and instances.
		///		1 - if set this will number all classes with possible values [1 .. classCnt]
		///		2 - if set this will number all classes with possible values [1 .. propertyCnt]
		///		4 - if set this will number all classes with possible values [1 .. instanceCnt]
		///
		///	Note: when enabling ordered handles be aware that classes, properties and instances
		///		  can share the same handles, using the correct argument cannot be checked anymore
		///		  by the library itself. This could result in crashes in case of incorrect assignments
		///		  by the hosting application.
		///	Note: internally there is no performance gain/loss. This is purely meant for situations
		///		  where the hosting application can benefit performance wise from having an ordered list.
		///	Note: use in combination with other libraries is not advised, i.e. when combined with the
		///		  IFC generation from the IFC Engine component for example
		/// </summary>
		[DllImport(libengine, EntryPoint = "OrderedHandles")]
		public static extern void OrderedHandles(Int64 model, out Int64 classCnt, out Int64 propertyCnt, out Int64 instanceCnt, UInt64 setting, UInt64 mask);

		[DllImport(libengine, EntryPoint = "OrderedHandles")]
		public static extern void OrderedHandles(Int64 model, out Int64 classCnt, out Int64 propertyCnt, IntPtr instanceCnt, UInt64 setting, UInt64 mask);

		[DllImport(libengine, EntryPoint = "OrderedHandles")]
		public static extern void OrderedHandles(Int64 model, out Int64 classCnt, IntPtr propertyCnt, out Int64 instanceCnt, UInt64 setting, UInt64 mask);

		[DllImport(libengine, EntryPoint = "OrderedHandles")]
		public static extern void OrderedHandles(Int64 model, out Int64 classCnt, IntPtr propertyCnt, IntPtr instanceCnt, UInt64 setting, UInt64 mask);

		[DllImport(libengine, EntryPoint = "OrderedHandles")]
		public static extern void OrderedHandles(Int64 model, IntPtr classCnt, out Int64 propertyCnt, out Int64 instanceCnt, UInt64 setting, UInt64 mask);

		[DllImport(libengine, EntryPoint = "OrderedHandles")]
		public static extern void OrderedHandles(Int64 model, IntPtr classCnt, out Int64 propertyCnt, IntPtr instanceCnt, UInt64 setting, UInt64 mask);

		[DllImport(libengine, EntryPoint = "OrderedHandles")]
		public static extern void OrderedHandles(Int64 model, IntPtr classCnt, IntPtr propertyCnt, out Int64 instanceCnt, UInt64 setting, UInt64 mask);

		[DllImport(libengine, EntryPoint = "OrderedHandles")]
		public static extern void OrderedHandles(Int64 model, IntPtr classCnt, IntPtr propertyCnt, IntPtr instanceCnt, UInt64 setting, UInt64 mask);

		/// <summary>
		///		PeelArray                                               (https://rdf.bg/gkdoc/index.html?topic=PeelArray&lang=CS64)
		///
		///	This function introduces functionality that is missing or complicated in some programming languages.
		///	The attribute inValue is a reference to an array of references. The attribute outValue is a reference to the same array,
		///	however a number of elements earlier or further, i.e. number of elements being attribute elementSize. Be aware that as
		///	we are talking about references the offset is depending on 32 bit/64 bit compilation.
		/// </summary>
		[DllImport(libengine, EntryPoint = "PeelArray")]
		public static extern void PeelArray(ref IntPtr inValue, out IntPtr outValue, Int64 elementSize);

		/// <summary>
		///		SetInternalCheck                                        (https://rdf.bg/gkdoc/index.html?topic=SetInternalCheck&lang=CS64)
		///
		///	This function allows to enable or disable several active consistency checks. Enabling the checks can 
		///	introduce performance effects; it is helpful for and meant for debugging on client side.
		///	If model is zero the consistency checks are set for all open and to be created models.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetInternalCheck")]
		public static extern void SetInternalCheck(Int64 model, UInt64 setting, UInt64 mask);

		/// <summary>
		///		GetInternalCheck                                        (https://rdf.bg/gkdoc/index.html?topic=GetInternalCheck&lang=CS64)
		///
		///	This function returns all current enabled active consistency checks given the mask the function is 
		///	called for.
		///	When leaving mask and setting zero it will return all bits that can be set.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInternalCheck")]
		public static extern UInt64 GetInternalCheck(Int64 model, UInt64 mask);

		/// <summary>
		///		GetInternalCheckIssueCnt                                (https://rdf.bg/gkdoc/index.html?topic=GetInternalCheckIssueCnt&lang=CS64)
		///
		///	This function returns all issues found and not retrieved by the hosting application through 
		///	GetInternalCheckIssue()/GetInternalCheckIssueW().
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInternalCheckIssueCnt")]
		public static extern Int64 GetInternalCheckIssueCnt(Int64 model);

		/// <summary>
		///		GetInternalCheckIssue                                   (https://rdf.bg/gkdoc/index.html?topic=GetInternalCheckIssue&lang=CS64)
		///
		///	This function returns the oldest issues in the list of issues and reduces the list of issues with 1.
		///	The name and description represent the issue as ASCII string, if relevant the relating owlInstance
		///	will be returned through relatedOwlInstance.
		///	Name, Description and relatedOwlInstance are optional.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInternalCheckIssue")]
		public static extern void GetInternalCheckIssue(Int64 model, out IntPtr name, out IntPtr description, out Int64 relatedOwlInstance);

		/// <summary>
		///		GetInternalCheckIssueW                                  (https://rdf.bg/gkdoc/index.html?topic=GetInternalCheckIssueW&lang=CS64)
		///
		///	This function returns the oldest issues in the list of issues and reduces the list of issues with 1.
		///	The name and description represent the issue as Unicode string, if relevant the relating owlInstance
		///	will be returned through relatedOwlInstance.
		///	Name, Description and relatedOwlInstance are optional.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInternalCheckIssueW")]
		public static extern void GetInternalCheckIssueW(Int64 model, out IntPtr name, out IntPtr description, out Int64 relatedOwlInstance);

		/// <summary>
		///		ValidateResource                                        (https://rdf.bg/gkdoc/index.html?topic=ValidateResource&lang=CS64)
		///
		///	This function starts an internal validation on a resource. Any rdfsResource can be used as input.
		///	If nothing unexpected is found the return value is 0.
		/// </summary>
		[DllImport(libengine, EntryPoint = "ValidateResource")]
		public static extern Int64 ValidateResource(Int64 rdfsResource);

		/// <summary>
		///		CloseSession                                            (https://rdf.bg/gkdoc/index.html?topic=CloseSession&lang=CS64)
		///
		///	This function closes the session, after this call the geometry kernel cannot be used anymore.
		/// </summary>
		[DllImport(libengine, EntryPoint = "CloseSession")]
		public static extern Int64 CloseSession();

		/// <summary>
		///		CleanMemory                                             (https://rdf.bg/gkdoc/index.html?topic=CleanMemory&lang=CS64)
		///
		///		This function ..
		/// </summary>
		[DllImport(libengine, EntryPoint = "CleanMemory")]
		public static extern void CleanMemory();

		/// <summary>
		///		ClearCache                                              (https://rdf.bg/gkdoc/index.html?topic=ClearCache&lang=CS64)
		///
		///		This function ..
		/// </summary>
		[DllImport(libengine, EntryPoint = "ClearCache")]
		public static extern void ClearCache(Int64 model);

		/// <summary>
		///		AllocModelMemory                                        (https://rdf.bg/gkdoc/index.html?topic=AllocModelMemory&lang=CS64)
		///
		///	Allocates model associated memory.
		///	Memory is disposed when model is closed
		/// </summary>
		[DllImport(libengine, EntryPoint = "AllocModelMemory")]
		public static extern Int64 AllocModelMemory(Int64 model, Int64 size);

		/// <summary>
		///		SetExternalReferenceData                                (https://rdf.bg/gkdoc/index.html?topic=SetExternalReferenceData&lang=CS64)
		///
		///	Sets application data on model, class, property, instance
		///	Returns 0 on error, 1 on success
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetExternalReferenceData")]
		public static extern Int64 SetExternalReferenceData(Int64 rdfsResource, Int64 identifier, out IntPtr data);

		/// <summary>
		///		GetExternalReferenceData                                (https://rdf.bg/gkdoc/index.html?topic=GetExternalReferenceData&lang=CS64)
		///
		///	Gets application data from model, class, property, instance that were previously set by SetExternalReferenceData
		///	Returns 0 on error, 1 on success
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetExternalReferenceData")]
		public static extern Int64 GetExternalReferenceData(Int64 rdfsResource, Int64 identifier);

		/// <summary>
		///		GetExternalReferenceDataId                              (https://rdf.bg/gkdoc/index.html?topic=GetExternalReferenceDataId&lang=CS64)
		///
		///	Returns a key id can be used in calls to Get/SetExternalReferenceData to keep application data on GK entities
		///	During model lifetime the id is the same for given string and different for different strings
		///	Returns 0 on error
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetExternalReferenceDataId")]
		public static extern Int64 GetExternalReferenceDataId(Int64 model, string uniqueAppName);

		[DllImport(libengine, EntryPoint = "GetExternalReferenceDataId")]
		public static extern Int64 GetExternalReferenceDataId(Int64 model, byte[] uniqueAppName);

		//
		//  File IO/Stream/Copy API Calls
		//

		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		public delegate Int64 ReadCallBackFunction(IntPtr value);

		[UnmanagedFunctionPointer(CallingConvention.StdCall)]
		public delegate void WriteCallBackFunction(IntPtr value, Int64 size);

		/// <summary>
		///		CreateModel                                             (https://rdf.bg/gkdoc/index.html?topic=CreateModel&lang=CS64)
		///
		///	This function creates and empty model.
		///	References inside to other ontologies will be included.
		///	A handle to the model will be returned, or 0 in case something went wrong.
		/// </summary>
		[DllImport(libengine, EntryPoint = "CreateModel")]
		public static extern Int64 CreateModel();

		/// <summary>
		///		OpenModel                                               (https://rdf.bg/gkdoc/index.html?topic=OpenModel&lang=CS64)
		///
		///	This function opens the model on location file name.
		///	References inside to other ontologies will be included.
		///	A handle to the model will be returned, or 0 in case something went wrong.
		/// </summary>
		[DllImport(libengine, EntryPoint = "OpenModel")]
		public static extern Int64 OpenModel(string fileName);

		[DllImport(libengine, EntryPoint = "OpenModel")]
		public static extern Int64 OpenModel(byte[] fileName);

		/// <summary>
		///		OpenModelW                                              (https://rdf.bg/gkdoc/index.html?topic=OpenModelW&lang=CS64)
		///
		///	This function opens the model on location file name.
		///	References inside to other ontologies will be included.
		///	A handle to the model will be returned, or 0 in case something went wrong.
		/// </summary>
		[DllImport(libengine, EntryPoint = "OpenModelW")]
		public static extern Int64 OpenModelW(string fileName);

		[DllImport(libengine, EntryPoint = "OpenModelW")]
		public static extern Int64 OpenModelW(byte[] fileName);

		/// <summary>
		///		OpenModelS                                              (https://rdf.bg/gkdoc/index.html?topic=OpenModelS&lang=CS64)
		///
		///	This function opens the model via a stream.
		///	References inside to other ontologies will be included.
		///	A handle to the model will be returned, or 0 in case something went wrong.
		/// </summary>
		[DllImport(libengine, EntryPoint = "OpenModelS")]
		public static extern Int64 OpenModelS([MarshalAs(UnmanagedType.FunctionPtr)] ReadCallBackFunction callback);

		/// <summary>
		///		OpenModelA                                              (https://rdf.bg/gkdoc/index.html?topic=OpenModelA&lang=CS64)
		///
		///	This function opens the model via an array.
		///	References inside to other ontologies will be included.
		///	A handle to the model will be returned, or 0 in case something went wrong.
		/// </summary>
		[DllImport(libengine, EntryPoint = "OpenModelA")]
		public static extern Int64 OpenModelA(byte[] content, Int64 size);

		/// <summary>
		///		ImportModel                                             (https://rdf.bg/gkdoc/index.html?topic=ImportModel&lang=CS64)
		///
		///	This function imports a design tree on location file name.
		///	The design tree will be added to the given existing model.
		///	The return value contains the first instance not referenced by any other instance or zero 
		///	if it does not exist. In case the imported model is created with SaveInstanceTree() this instance is 
		///	unique and equal to the instance used within the call SaveInstanceTree().
		/// </summary>
		[DllImport(libengine, EntryPoint = "ImportModel")]
		public static extern Int64 ImportModel(Int64 model, string fileName);

		[DllImport(libengine, EntryPoint = "ImportModel")]
		public static extern Int64 ImportModel(Int64 model, byte[] fileName);

		/// <summary>
		///		ImportModelW                                            (https://rdf.bg/gkdoc/index.html?topic=ImportModelW&lang=CS64)
		///
		///	This function imports a design tree on location file name.
		///	The design tree will be added to the given existing model.
		///	The return value contains the first instance not referenced by any other instance or zero 
		///	if it does not exist. In case the imported model is created with SaveInstanceTree() this instance is 
		///	unique and equal to the instance used within the call SaveInstanceTree().
		/// </summary>
		[DllImport(libengine, EntryPoint = "ImportModelW")]
		public static extern Int64 ImportModelW(Int64 model, string fileName);

		[DllImport(libengine, EntryPoint = "ImportModelW")]
		public static extern Int64 ImportModelW(Int64 model, byte[] fileName);

		/// <summary>
		///		ImportModelS                                            (https://rdf.bg/gkdoc/index.html?topic=ImportModelS&lang=CS64)
		///
		///	This function imports a design tree via a stream.
		///	The design tree will be added to the given existing model.
		///	The return value contains the first instance not referenced by any other instance or zero 
		///	if it does not exist. In case the imported model is created with SaveInstanceTree() this instance is 
		///	unique and equal to the instance used within the call SaveInstanceTree().
		/// </summary>
		[DllImport(libengine, EntryPoint = "ImportModelS")]
		public static extern Int64 ImportModelS(Int64 model, [MarshalAs(UnmanagedType.FunctionPtr)] ReadCallBackFunction callback);

		/// <summary>
		///		ImportModelA                                            (https://rdf.bg/gkdoc/index.html?topic=ImportModelA&lang=CS64)
		///
		///	This function imports a design tree via an array.
		///	The design tree will be added to the given existing model.
		///	The return value contains the first instance not referenced by any other instance or zero 
		///	if it does not exist. In case the imported model is created with SaveInstanceTree() this instance is 
		///	unique and equal to the instance used within the call SaveInstanceTree().
		/// </summary>
		[DllImport(libengine, EntryPoint = "ImportModelA")]
		public static extern Int64 ImportModelA(Int64 model, byte[] content, Int64 size);

		/// <summary>
		///		SaveInstanceTree                                        (https://rdf.bg/gkdoc/index.html?topic=SaveInstanceTree&lang=CS64)
		///
		///	This function saves the selected instance and its dependencies on location file name.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - owlInstance is NULL or not recognized as an instance handle
		///		2 - file at path location cannot be created/overwritten
		/// </summary>
		[DllImport(libengine, EntryPoint = "SaveInstanceTree")]
		public static extern Int64 SaveInstanceTree(Int64 owlInstance, string fileName);

		[DllImport(libengine, EntryPoint = "SaveInstanceTree")]
		public static extern Int64 SaveInstanceTree(Int64 owlInstance, byte[] fileName);

		/// <summary>
		///		SaveInstanceTreeW                                       (https://rdf.bg/gkdoc/index.html?topic=SaveInstanceTreeW&lang=CS64)
		///
		///	This function saves the selected instance and its dependencies on location file name.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - owlInstance is NULL or not recognized as an instance handle
		///		2 - file at path location cannot be created/overwritten
		/// </summary>
		[DllImport(libengine, EntryPoint = "SaveInstanceTreeW")]
		public static extern Int64 SaveInstanceTreeW(Int64 owlInstance, string fileName);

		[DllImport(libengine, EntryPoint = "SaveInstanceTreeW")]
		public static extern Int64 SaveInstanceTreeW(Int64 owlInstance, byte[] fileName);

		/// <summary>
		///		SaveInstanceTreeS                                       (https://rdf.bg/gkdoc/index.html?topic=SaveInstanceTreeS&lang=CS64)
		///
		///	This function saves the selected instance and its dependencies in a stream.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - owlInstance is NULL or not recognized as an instance handle
		///		2 - callback unknown or size is zero
		/// </summary>
		[DllImport(libengine, EntryPoint = "SaveInstanceTreeS")]
		public static extern Int64 SaveInstanceTreeS(Int64 owlInstance, [MarshalAs(UnmanagedType.FunctionPtr)] WriteCallBackFunction callback, Int64 size);

		/// <summary>
		///		SaveInstanceTreeA                                       (https://rdf.bg/gkdoc/index.html?topic=SaveInstanceTreeA&lang=CS64)
		///
		///	This function saves the selected instance and its dependencies in an array.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - owlInstance is NULL or not recognized as an instance handle
		///		2 - content or size is zero
		/// </summary>
		[DllImport(libengine, EntryPoint = "SaveInstanceTreeA")]
		public static extern Int64 SaveInstanceTreeA(Int64 owlInstance, byte[] content, out Int64 size);

		/// <summary>
		///		SaveInstanceNetwork                                     (https://rdf.bg/gkdoc/index.html?topic=SaveInstanceNetwork&lang=CS64)
		///
		///	This function saves the selected instance and its dependencies on location file name.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - owlInstance is NULL or not recognized as an instance handle
		///		2 - file at path location cannot be created/overwritten
		/// </summary>
		[DllImport(libengine, EntryPoint = "SaveInstanceNetwork")]
		public static extern Int64 SaveInstanceNetwork(Int64 owlInstance, [param: MarshalAs(UnmanagedType.U1)] bool includeInverseRelations, string fileName);

		[DllImport(libengine, EntryPoint = "SaveInstanceNetwork")]
		public static extern Int64 SaveInstanceNetwork(Int64 owlInstance, [param: MarshalAs(UnmanagedType.U1)] bool includeInverseRelations, byte[] fileName);

		/// <summary>
		///		SaveInstanceNetworkW                                    (https://rdf.bg/gkdoc/index.html?topic=SaveInstanceNetworkW&lang=CS64)
		///
		///	This function saves the selected instance and its dependencies on location file name.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - owlInstance is NULL or not recognized as an instance handle
		///		2 - file at path location cannot be created/overwritten
		/// </summary>
		[DllImport(libengine, EntryPoint = "SaveInstanceNetworkW")]
		public static extern Int64 SaveInstanceNetworkW(Int64 owlInstance, [param: MarshalAs(UnmanagedType.U1)] bool includeInverseRelations, string fileName);

		[DllImport(libengine, EntryPoint = "SaveInstanceNetworkW")]
		public static extern Int64 SaveInstanceNetworkW(Int64 owlInstance, [param: MarshalAs(UnmanagedType.U1)] bool includeInverseRelations, byte[] fileName);

		/// <summary>
		///		SaveInstanceNetworkS                                    (https://rdf.bg/gkdoc/index.html?topic=SaveInstanceNetworkS&lang=CS64)
		///
		///	This function saves the selected instance and its dependencies in a stream.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - owlInstance is NULL or not recognized as an instance handle
		///		2 - callback unknown or size is zero
		/// </summary>
		[DllImport(libengine, EntryPoint = "SaveInstanceNetworkS")]
		public static extern Int64 SaveInstanceNetworkS(Int64 owlInstance, [param: MarshalAs(UnmanagedType.U1)] bool includeInverseRelations, [MarshalAs(UnmanagedType.FunctionPtr)] WriteCallBackFunction callback, Int64 size);

		/// <summary>
		///		SaveInstanceNetworkA                                    (https://rdf.bg/gkdoc/index.html?topic=SaveInstanceNetworkA&lang=CS64)
		///
		///	This function saves the selected instance and its dependencies in an array.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - owlInstance is NULL or not recognized as an instance handle
		///		2 - content or size is zero
		/// </summary>
		[DllImport(libengine, EntryPoint = "SaveInstanceNetworkA")]
		public static extern Int64 SaveInstanceNetworkA(Int64 owlInstance, [param: MarshalAs(UnmanagedType.U1)] bool includeInverseRelations, byte[] content, out Int64 size);

		/// <summary>
		///		SaveModel                                               (https://rdf.bg/gkdoc/index.html?topic=SaveModel&lang=CS64)
		///
		///	This function saves the current model on location file name.
		///
		///	It is allowed to use a class, property or instance handle instead of the model handle.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as an model (or class/property/instance) handle
		///		2 - content or size is zero
		/// </summary>
		[DllImport(libengine, EntryPoint = "SaveModel")]
		public static extern Int64 SaveModel(Int64 model, string fileName);

		[DllImport(libengine, EntryPoint = "SaveModel")]
		public static extern Int64 SaveModel(Int64 model, byte[] fileName);

		/// <summary>
		///		SaveModelW                                              (https://rdf.bg/gkdoc/index.html?topic=SaveModelW&lang=CS64)
		///
		///	This function saves the current model on location file name.
		///
		///	It is allowed to use a class, property or instance handle instead of the model handle.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - model is NULL or not recognized as an model (or class/property/instance) handle
		///		2 - content or size is zero
		/// </summary>
		[DllImport(libengine, EntryPoint = "SaveModelW")]
		public static extern Int64 SaveModelW(Int64 model, string fileName);

		[DllImport(libengine, EntryPoint = "SaveModelW")]
		public static extern Int64 SaveModelW(Int64 model, byte[] fileName);

		/// <summary>
		///		SaveModelS                                              (https://rdf.bg/gkdoc/index.html?topic=SaveModelS&lang=CS64)
		///
		///	This function saves the current model in a stream.
		///
		///	It is allowed to use a class, property or instance handle instead of the model handle.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - owlInstance is NULL or not recognized as an instance handle
		///		2 - callback unknown or size is zero
		/// </summary>
		[DllImport(libengine, EntryPoint = "SaveModelS")]
		public static extern Int64 SaveModelS(Int64 model, [MarshalAs(UnmanagedType.FunctionPtr)] WriteCallBackFunction callback, Int64 size);

		/// <summary>
		///		SaveModelA                                              (https://rdf.bg/gkdoc/index.html?topic=SaveModelA&lang=CS64)
		///
		///	This function saves the current model in an array.
		///
		///	It is allowed to use a class, property or instance handle instead of the model handle.
		///
		///	If save operation finished succesfully the return value will be 0, in case of non-zero value:
		///		1 - owlInstance is NULL or not recognized as an instance handle
		///		2 - content or size is zero
		/// </summary>
		[DllImport(libengine, EntryPoint = "SaveModelA")]
		public static extern Int64 SaveModelA(Int64 model, byte[] content, out Int64 size);

		/// <summary>
		///		SetOverrideFileIO                                       (https://rdf.bg/gkdoc/index.html?topic=SetOverrideFileIO&lang=CS64)
		///
		///	This function overrides the type of file saved/exported independent of the extension given.
		///	By default the extension of the file name will define the type saved/exported:
		///		.rdf => generated RDF serialized content
		///		.ttl => generated TTL serialized content
		///		.bin => generated BIN/X serialized content
		///
		///	Available formats
		///		RDF
		///		TTL
		///		BIN/L - readable but large BIN format
		///		BIN/S - Optimized Binary, only running within given revision 
		///		BIN/X - Optimized Binary, running in all revisions supporting BIN/X
		///
		///	Force file type (overrides extension), works only on save (open selects correct type automatically)
		///		bit0	bit1	bit2
		///		  0		  0		  0		[default] unset forced file type
		///		  0		  0		  1		RESERVED
		///		  0		  1		  0		TTL
		///		  0		  1		  1		RDF
		///		  1		  0		  0		BIN/X
		///		  1		  0		  1		BIN/S
		///		  1		  1		  0		RESERVED
		///		  1		  1		  1		BIN/L
		///
		///	Force exporting as Base64
		///		bit4
		///		  0		do not use Base64
		///		  1		use Base64 (only works for BIN/S and BIN/X), on other formats no effect
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetOverrideFileIO")]
		public static extern void SetOverrideFileIO(Int64 model, UInt64 setting, UInt64 mask);

		/// <summary>
		///		GetOverrideFileIO                                       (https://rdf.bg/gkdoc/index.html?topic=GetOverrideFileIO&lang=CS64)
		///
		///	This function get the current overrides for type of file saved/exported independent of the extension given.
		///	By default the extension of the file name will define the type saved/exported:
		///		.rdf => generated RDF serialized content
		///		.ttl => generated TTL serialized content
		///		.bin => generated BIN/X serialized content
		///
		///	Available formats
		///		RDF
		///		TTL
		///		BIN/L - readable but large BIN format
		///		BIN/S - Optimized Binary, only running within given revision 
		///		BIN/X - Optimized Binary, running in all revisions supporting BIN/X
		///
		///	Force file type (overrides extension), works only on save (open selects correct type automatically)
		///		bit0	bit1	bit2
		///		  0		  0		  0		[default] unset forced file type
		///		  0		  0		  1		RESERVED
		///		  0		  1		  0		TTL
		///		  0		  1		  1		RDF
		///		  1		  0		  0		BIN/X
		///		  1		  0		  1		BIN/S
		///		  1		  1		  0		RESERVED
		///		  1		  1		  1		BIN/L
		///
		///	Force exporting as Base64
		///		bit4
		///		  0		do not use Base64
		///		  1		use Base64 (only works for BIN/S and BIN/X), on other formats no effect
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetOverrideFileIO")]
		public static extern UInt64 GetOverrideFileIO(Int64 model, UInt64 mask);

		/// <summary>
		///		CopyInstanceTree                                        (https://rdf.bg/gkdoc/index.html?topic=CopyInstanceTree&lang=CS64)
		///
		///	This function copies the instance tree towards a new model.
		///	In case model is empty a new model will be created (the handle to this new model can be retrieved through
		///	the call GetModel() based on the return value of this call).
		///	The model can be any open model, it can be zero (a new model will be created on-the-fly) and it can be
		///	the same model as the model owlInstance is defined within, in this case just a perfect copy of the
		///	original instance tree.
		///
		///	The return value is the handle to the copied owlInstance in the model of choice.
		/// </summary>
		[DllImport(libengine, EntryPoint = "CopyInstanceTree")]
		public static extern Int64 CopyInstanceTree(Int64 owlInstance, Int64 targetModel);

		/// <summary>
		///		CopyInstanceNetwork                                     (https://rdf.bg/gkdoc/index.html?topic=CopyInstanceNetwork&lang=CS64)
		///
		///	This function copies the instance network towards a new model.
		///	An instance network is different from an instance tree in that it can contain 'loops', the performance
		///	from this call will be slower in case the tree/network is sparse.
		///	In case model is empty a new model will be created (the handle to this new model can be retrieved through
		///	the call GetModel() based on the return value of this call).
		///	The model can be any open model, it can be zero (a new model will be created on-the-fly) and it can be
		///	the same model as the model owlInstance is defined within, in this case just a perfect copy of the
		///	original instance tree.
		///
		///	In case it is known we are talking about a tree (i.e. no internal loops) and inverse relations can be ignored
		///	the call CopyInstanceTree is a better choice concerning performance.
		///
		///	The return value is the handle to the copied owlInstance in the model of choice.
		/// </summary>
		[DllImport(libengine, EntryPoint = "CopyInstanceNetwork")]
		public static extern Int64 CopyInstanceNetwork(Int64 owlInstance, [param: MarshalAs(UnmanagedType.U1)] bool includeInverseRelations, Int64 targetModel);

		/// <summary>
		///		EncodeBase64                                            (https://rdf.bg/gkdoc/index.html?topic=EncodeBase64&lang=CS64)
		///
		///	Function to encode any data input array into a BASE64 string.
		///
		///	The output string has to be allocated by the host. The return value defines the length of the string size in bytes.
		///
		///	Terminator adds a 0 element to the end of the BASE64 generated string, it will NOT increase the length.
		///
		///	If output is nullptr the length will be calculated but the string itself will not be generated.
		/// </summary>
		[DllImport(libengine, EntryPoint = "EncodeBase64")]
		public static extern Int64 EncodeBase64(string output, byte[] input, Int64 size, [param: MarshalAs(UnmanagedType.U1)] bool terminator);

		[DllImport(libengine, EntryPoint = "EncodeBase64")]
		public static extern Int64 EncodeBase64(byte[] output, byte[] input, Int64 size, [param: MarshalAs(UnmanagedType.U1)] bool terminator);

		/// <summary>
		///		EncodeBase64W                                           (https://rdf.bg/gkdoc/index.html?topic=EncodeBase64W&lang=CS64)
		///
		///	Function to encode any data input array into a BASE64 string.
		///
		///	The output string has to be allocated by the host. The return value defines the length of the string size in bytes.
		///
		///	Terminator adds a 0 element to the end of the BASE64 generated string, it will NOT increase the length.
		///
		///	If output is nullptr the length will be calculated but the string itself will not be generated.
		/// </summary>
		[DllImport(libengine, EntryPoint = "EncodeBase64W")]
		public static extern Int64 EncodeBase64W(string output, byte[] input, Int64 size, [param: MarshalAs(UnmanagedType.U1)] bool terminator);

		[DllImport(libengine, EntryPoint = "EncodeBase64W")]
		public static extern Int64 EncodeBase64W(byte[] output, byte[] input, Int64 size, [param: MarshalAs(UnmanagedType.U1)] bool terminator);

		/// <summary>
		///		DecodeBase64                                            (https://rdf.bg/gkdoc/index.html?topic=DecodeBase64&lang=CS64)
		///
		///	Function to decode a BASE64 string into any data output array.
		///
		///	The BASE64 string is measured by the (non-zero) size given or by the terminator.
		///
		///	If output is nullptr the length will be calculated but the string itself will not be generated.
		/// </summary>
		[DllImport(libengine, EntryPoint = "DecodeBase64")]
		public static extern Int64 DecodeBase64(byte[] output, string input, Int64 size);

		[DllImport(libengine, EntryPoint = "DecodeBase64")]
		public static extern Int64 DecodeBase64(byte[] output, byte[] input, Int64 size);

		/// <summary>
		///		DecodeBase64W                                           (https://rdf.bg/gkdoc/index.html?topic=DecodeBase64W&lang=CS64)
		///
		///	Function to decode a BASE64 string into any data output array.
		///
		///	The BASE64 string is measured by the (non-zero) size given or by the terminator.
		///
		///	If output is nullptr the length will be calculated but the string itself will not be generated.
		/// </summary>
		[DllImport(libengine, EntryPoint = "DecodeBase64W")]
		public static extern Int64 DecodeBase64W(byte[] output, string input, Int64 size);

		[DllImport(libengine, EntryPoint = "DecodeBase64W")]
		public static extern Int64 DecodeBase64W(byte[] output, byte[] input, Int64 size);

		/// <summary>
		///		CopyModel                                               (https://rdf.bg/gkdoc/index.html?topic=CopyModel&lang=CS64)
		///
		///	This function copies the complete structure of a model towards another or new model.
		///	In case the targetModel is empty a new model will be created.
		///	The owlInstance array (values) and it's cardinality (card) can be empty, in case they are
		///	non-empty the values are expected to contain owlInstance handles referencing in the source model
		///	after a successful copy the values will be adjusted into values referencing the copied owl instances
		///	in the new model. the list of values does not have to be complete or even unique and can even be empty.
		///
		///	sourceModel is not allowed to be empty, targetModel however can be empty or even equal to the source model.
		///
		///	The return value is the targetModel or in case this value was empty the newly created model.
		/// </summary>
		[DllImport(libengine, EntryPoint = "CopyModel")]
		public static extern Int64 CopyModel(Int64 sourceModel, Int64 targetModel, out Int64 values, Int64 card);

		/// <summary>
		///		CloseModel                                              (https://rdf.bg/gkdoc/index.html?topic=CloseModel&lang=CS64)
		///
		///	This function closes the model. After this call none of the instances and classes within the model
		///	can be used anymore, also garbage collection is not allowed anymore, in default compilation the
		///	model itself will be known in the kernel, however known to be disabled. Calls containing the model
		///	reference will be protected from crashing when called.
		/// </summary>
		[DllImport(libengine, EntryPoint = "CloseModel")]
		public static extern Int64 CloseModel(Int64 model);

		/// <summary>
		///		IsModel                                                 (https://rdf.bg/gkdoc/index.html?topic=IsModel&lang=CS64)
		///
		///	Returns OwlModel if the argument rdfsResource is an actual active model. It returns 0 in all other cases,
		///	i.e. this could mean the model is already closed or the session is closed.
		///	It could also mean it represents a handle to another resource, for example a property, instance or class.
		/// </summary>
		[DllImport(libengine, EntryPoint = "IsModel")]
		public static extern Int64 IsModel(Int64 rdfsResource);

		//
		//  Design Tree Classes API Calls
		//

		/// <summary>
		///		CreateClass                                             (https://rdf.bg/gkdoc/index.html?topic=CreateClass&lang=CS64)
		///
		///	Returns a handle to an on the fly created class, however when
		///	a class with this name already exists the handle of existing class will be returned.
		///
		///	The following reasons will cause a return value of 0:
		///		-	when the name is already used for an instance or property;
		///		-	if the model input is zero or not a model handle.
		///
		///	Giving the class a name is optional, if a name is not given it will receive an automatically generated name,
		///	it's automatically generated name can change between sessions.
		/// </summary>
		[DllImport(libengine, EntryPoint = "CreateClass")]
		public static extern Int64 CreateClass(Int64 model, string name);

		[DllImport(libengine, EntryPoint = "CreateClass")]
		public static extern Int64 CreateClass(Int64 model, byte[] name);

		/// <summary>
		///		CreateClassW                                            (https://rdf.bg/gkdoc/index.html?topic=CreateClassW&lang=CS64)
		///
		///	Returns a handle to an on the fly created class, however when
		///	a class with this name already exists the handle of existing class will be returned.
		///
		///	The following reasons will cause a return value of 0:
		///		-	when the name is already used for an instance or property;
		///		-	if the model input is zero or not a model handle.
		///
		///	Giving the class a name is optional, if a name is not given it will receive an automatically generated name,
		///	it's automatically generated name can change between sessions.
		/// </summary>
		[DllImport(libengine, EntryPoint = "CreateClassW")]
		public static extern Int64 CreateClassW(Int64 model, string name);

		[DllImport(libengine, EntryPoint = "CreateClassW")]
		public static extern Int64 CreateClassW(Int64 model, byte[] name);

		/// <summary>
		///		GetClassByName                                          (https://rdf.bg/gkdoc/index.html?topic=GetClassByName&lang=CS64)
		///
		///	Returns a handle to the class as stored inside.
		///	When there is no class with such a name the return value is 0 (note that GetModellingStyle(..) can change this behavior).
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetClassByName")]
		public static extern Int64 GetClassByName(Int64 model, string name);

		[DllImport(libengine, EntryPoint = "GetClassByName")]
		public static extern Int64 GetClassByName(Int64 model, byte[] name);

		/// <summary>
		///		GetClassByNameW                                         (https://rdf.bg/gkdoc/index.html?topic=GetClassByNameW&lang=CS64)
		///
		///	Returns a handle to the class as stored inside.
		///	When there is no class with such a name the return value is 0 (note that GetModellingStyle(..) can change this behavior).
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetClassByNameW")]
		public static extern Int64 GetClassByNameW(Int64 model, string name);

		[DllImport(libengine, EntryPoint = "GetClassByNameW")]
		public static extern Int64 GetClassByNameW(Int64 model, byte[] name);

		/// <summary>
		///		GetClassesByIterator                                    (https://rdf.bg/gkdoc/index.html?topic=GetClassesByIterator&lang=CS64)
		///
		///	Returns a handle to an class.
		///	If input class is zero, the handle will point to the first relevant class.
		///	If all classes are past (or no relevant classes are found), the function will return 0.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetClassesByIterator")]
		public static extern Int64 GetClassesByIterator(Int64 model, Int64 owlClass);

		/// <summary>
		///		SetClassParent                                          (https://rdf.bg/gkdoc/index.html?topic=SetClassParent&lang=CS64)
		///
		///	Defines a parent class relation of a given class. Multiple-inheritance is supported and behavior
		///	of parent classes is also inherited as well as cardinality restrictions on datatype properties and
		///	object properties (relations).
		///
		///	It adds parentOwlClass as immediate parent of owlClass if and only if parentOwlClass is not an
		///	ancestor of owlClass and owlClass is not an ancestor of parentOwlClass.
		///
		///	Returns owlClass if this call made any change to the parent class relation of owlClass.
		///
		///	It will return 0 in case:
		///		owlClass and/or parentOwlClass are 0
		///		owlClass equals parentOwlClass
		///		parentOwlClass is already (indirectly) a parent of owlClass
		///		owlClass is (indirectly) a parent of parentOwlClass
		///
		///	It will return owlClass in case:
		///		parentOwlClass became a direct parent of owlClass and they were not related this manner before
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetClassParent")]
		public static extern Int64 SetClassParent(Int64 owlClass, Int64 parentOwlClass);

		/// <summary>
		///		SetClassParentEx                                        (https://rdf.bg/gkdoc/index.html?topic=SetClassParentEx&lang=CS64)
		///
		///	Defines a parent class relation of a given class. Multiple-inheritance is supported and behavior
		///	of parent classes is also inherited as well as cardinality restrictions on datatype properties and
		///	object properties (relations).
		///
		///	It adds parentOwlClass as immediate parent of owlClass if and only if parentOwlClass is not an
		///	ancestor of owlClass and owlClass is not an ancestor of parentOwlClass.
		///
		///	Returns owlClass if this call made any change to the parent class relation of owlClass.
		///
		///	It will return 0 in case:
		///		owlClass and/or parentOwlClass are 0
		///		owlClass equals parentOwlClass
		///		parentOwlClass is already (indirectly) a parent of owlClass
		///		owlClass is (indirectly) a parent of parentOwlClass
		///
		///	It will return owlClass in case:
		///		parentOwlClass became a direct parent of owlClass and they were not related this manner before
		///
		///	This call has the same behavior as SetClassParent, however needs to be
		///	used in case classes are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetClassParentEx")]
		public static extern Int64 SetClassParentEx(Int64 model, Int64 owlClass, Int64 parentOwlClass);

		/// <summary>
		///		UnsetClassParent                                        (https://rdf.bg/gkdoc/index.html?topic=UnsetClassParent&lang=CS64)
		///
		///	Defines a parent class relation of a given class. Multiple-inheritance is supported and behavior
		///	of parent classes is also inherited as well as cardinality restrictions on datatype properties and
		///	object properties (relations).
		///
		///	It removes parentOwlClass as immediate parents of owlClass if result is consistent.
		///
		///	It will return 0 in case:
		///		owlClass and/or parentOwlClass are 0
		///		owlClass equals parentOwlClass
		///		parentOwlClass was not a direct parent of owlClass (could be as another parent class of owlClass has parentOwlClass as parent)
		///
		///	It will return owlClass in case:
		///		parentOwlClass was a direct parent of owlClass and is now removed
		/// </summary>
		[DllImport(libengine, EntryPoint = "UnsetClassParent")]
		public static extern Int64 UnsetClassParent(Int64 owlClass, Int64 parentOwlClass);

		/// <summary>
		///		UnsetClassParentEx                                      (https://rdf.bg/gkdoc/index.html?topic=UnsetClassParentEx&lang=CS64)
		///
		///	Defines a parent class relation of a given class. Multiple-inheritance is supported and behavior
		///	of parent classes is also inherited as well as cardinality restrictions on datatype properties and
		///	object properties (relations).
		///
		///	It removes parentOwlClass as immediate parents of owlClass if result is consistent.
		///
		///	It will return 0 in case:
		///		owlClass and/or parentOwlClass are 0
		///		owlClass equals parentOwlClass
		///		parentOwlClass was not a direct parent of owlClass (could be as another parent class of owlClass has parentOwlClass as parent)
		///
		///	It will return owlClass in case:
		///		parentOwlClass was a direct parent of owlClass and is now removed
		///
		///	This call has the same behavior as SetClassParent, however needs to be
		///	used in case classes are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "UnsetClassParentEx")]
		public static extern Int64 UnsetClassParentEx(Int64 model, Int64 owlClass, Int64 parentOwlClass);

		/// <summary>
		///		IsClassAncestor                                         (https://rdf.bg/gkdoc/index.html?topic=IsClassAncestor&lang=CS64)
		///
		///	Checks if the class has given ancestor
		///	Returns 0 if not or minimal generation number (1 for direct parent)
		/// </summary>
		[DllImport(libengine, EntryPoint = "IsClassAncestor")]
		public static extern Int64 IsClassAncestor(Int64 owlClass, Int64 ancestorOwlClass);

		/// <summary>
		///		GetClassParentsByIterator                               (https://rdf.bg/gkdoc/index.html?topic=GetClassParentsByIterator&lang=CS64)
		///
		///	Returns the next parent of the class.
		///	If input parent is zero, the handle will point to the first relevant parent.
		///	If all parent are past (or no relevant parent are found), the function will return 0.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetClassParentsByIterator")]
		public static extern Int64 GetClassParentsByIterator(Int64 owlClass, Int64 parentOwlClass);

		/// <summary>
		///		SetNameOfClass                                          (https://rdf.bg/gkdoc/index.html?topic=SetNameOfClass&lang=CS64)
		///
		///	Sets or updates the name of the class, it returns 0 on success.
		///
		///	Error return codes:
		///		0	successful
		///		1	argument owlClass is incorrect (not a proper handle to an active class)
		///		2	argument name is incorrect (nullptr or zero length name)
		///		3	the name of owlClass is locked
		///		4	name is already used by another class
		///		5	name is already used by a property
		///		6	name is already used by an instance
		///		7	undefined error
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetNameOfClass")]
		public static extern Int64 SetNameOfClass(Int64 owlClass, string name);

		[DllImport(libengine, EntryPoint = "SetNameOfClass")]
		public static extern Int64 SetNameOfClass(Int64 owlClass, byte[] name);

		/// <summary>
		///		SetNameOfClassW                                         (https://rdf.bg/gkdoc/index.html?topic=SetNameOfClassW&lang=CS64)
		///
		///	Sets or updates the name of the class, it returns 0 on success.
		///
		///	Error return codes:
		///		0	successful
		///		1	argument owlClass is incorrect (not a proper handle to an active class)
		///		2	argument name is incorrect (nullptr or zero length name)
		///		3	the name of owlClass is locked
		///		4	name is already used by another class
		///		5	name is already used by a property
		///		6	name is already used by an instance
		///		7	undefined error
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetNameOfClassW")]
		public static extern Int64 SetNameOfClassW(Int64 owlClass, string name);

		[DllImport(libengine, EntryPoint = "SetNameOfClassW")]
		public static extern Int64 SetNameOfClassW(Int64 owlClass, byte[] name);

		/// <summary>
		///		SetNameOfClassEx                                        (https://rdf.bg/gkdoc/index.html?topic=SetNameOfClassEx&lang=CS64)
		///
		///	Sets or updates the name of the class, it returns 0 on success.
		///
		///	Error return codes:
		///		0	successful
		///		1	argument model or owlClass is incorrect (not a proper handle to an active class)
		///		2	argument name is incorrect (nullptr or zero length name)
		///		3	the name of owlClass is locked
		///		4	name is already used by another class
		///		5	name is already used by a property
		///		6	name is already used by an instance
		///		7	undefined error
		///
		///	This call has the same behavior as SetNameOfClass, however needs to be
		///	used in case classes are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetNameOfClassEx")]
		public static extern Int64 SetNameOfClassEx(Int64 model, Int64 owlClass, string name);

		[DllImport(libengine, EntryPoint = "SetNameOfClassEx")]
		public static extern Int64 SetNameOfClassEx(Int64 model, Int64 owlClass, byte[] name);

		/// <summary>
		///		SetNameOfClassWEx                                       (https://rdf.bg/gkdoc/index.html?topic=SetNameOfClassWEx&lang=CS64)
		///
		///	Sets or updates the name of the class, it returns 0 on success.
		///
		///	Error return codes:
		///		0	successful
		///		1	argument model or owlClass is incorrect (not a proper handle to an active class)
		///		2	argument name is incorrect (nullptr or zero length name)
		///		3	the name of owlClass is locked
		///		4	name is already used by another class
		///		5	name is already used by a property
		///		6	name is already used by an instance
		///		7	undefined error
		///
		///	This call has the same behavior as SetNameOfClassW, however needs to be
		///	used in case classes are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetNameOfClassWEx")]
		public static extern Int64 SetNameOfClassWEx(Int64 model, Int64 owlClass, string name);

		[DllImport(libengine, EntryPoint = "SetNameOfClassWEx")]
		public static extern Int64 SetNameOfClassWEx(Int64 model, Int64 owlClass, byte[] name);

		/// <summary>
		///		GetNameOfClass                                          (https://rdf.bg/gkdoc/index.html?topic=GetNameOfClass&lang=CS64)
		///
		///	Returns the name of the class, if the class does not exist it returns nullptr.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetNameOfClass")]
		public static extern IntPtr GetNameOfClass(Int64 owlClass, out IntPtr name);

		public static string GetNameOfClass(Int64 owlClass)
		{
			IntPtr name = IntPtr.Zero;
			GetNameOfClass(owlClass, out name);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(name) ?? string.Empty;
		}

		/// <summary>
		///		GetNameOfClassW                                         (https://rdf.bg/gkdoc/index.html?topic=GetNameOfClassW&lang=CS64)
		///
		///	Returns the name of the class, if the class does not exist it returns nullptr.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetNameOfClassW")]
		public static extern IntPtr GetNameOfClassW(Int64 owlClass, out IntPtr name);

		public static string GetNameOfClassW(Int64 owlClass)
		{
			IntPtr name = IntPtr.Zero;
			GetNameOfClassW(owlClass, out name);
			return System.Runtime.InteropServices.Marshal.PtrToStringUni(name) ?? string.Empty;
		}

		/// <summary>
		///		GetNameOfClassEx                                        (https://rdf.bg/gkdoc/index.html?topic=GetNameOfClassEx&lang=CS64)
		///
		///	Returns the name of the class, if the class does not exist it returns nullptr.
		///
		///	This call has the same behavior as GetNameOfClass, however needs to be
		///	used in case properties are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetNameOfClassEx")]
		public static extern IntPtr GetNameOfClassEx(Int64 model, Int64 owlClass, out IntPtr name);

		public static string GetNameOfClassEx(Int64 model, Int64 owlClass)
		{
			IntPtr name = IntPtr.Zero;
			GetNameOfClassEx(model, owlClass, out name);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(name) ?? string.Empty;
		}

		/// <summary>
		///		GetNameOfClassWEx                                       (https://rdf.bg/gkdoc/index.html?topic=GetNameOfClassWEx&lang=CS64)
		///
		///	Returns the name of the class, if the class does not exist it returns nullptr.
		///
		///	This call has the same behavior as GetNameOfClassW, however needs to be
		///	used in case classes are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetNameOfClassWEx")]
		public static extern IntPtr GetNameOfClassWEx(Int64 model, Int64 owlClass, out IntPtr name);

		public static string GetNameOfClassWEx(Int64 model, Int64 owlClass)
		{
			IntPtr name = IntPtr.Zero;
			GetNameOfClassWEx(model, owlClass, out name);
			return System.Runtime.InteropServices.Marshal.PtrToStringUni(name) ?? string.Empty;
		}

		/// <summary>
		///		GetClassPropertyByIterator                              (https://rdf.bg/gkdoc/index.html?topic=GetClassPropertyByIterator&lang=CS64)
		///
		///	Returns a handle to a property.
		///	If input property is zero, the handle will point to the first property having cardinality restriction to the class.
		///	else it will point to next property with known restriction
		///	If all properties are past (or no relevant properties are found), the function will return 0.
		///	minCard and maxCard will contain restrictions for returned property
		///
		///	Note: this function does not return inherited restrictions.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetClassPropertyByIterator")]
		public static extern Int64 GetClassPropertyByIterator(Int64 owlClass, Int64 rdfProperty, out Int64 minCard, out Int64 maxCard);

		[DllImport(libengine, EntryPoint = "GetClassPropertyByIterator")]
		public static extern Int64 GetClassPropertyByIterator(Int64 owlClass, Int64 rdfProperty, IntPtr minCard, IntPtr maxCard);

		public static Int64 GetClassPropertyByIterator(Int64 owlClass, Int64 rdfProperty)
		{
			return GetClassPropertyByIterator(owlClass, rdfProperty, IntPtr.Zero, IntPtr.Zero);
		}

		/// <summary>
		///		GetClassPropertyByIteratorEx                            (https://rdf.bg/gkdoc/index.html?topic=GetClassPropertyByIteratorEx&lang=CS64)
		///
		///	Returns a handle to a property.
		///	If input property is zero, the handle will point to the first property having cardinality restriction to the class.
		///	else it will point to next property with known restriction
		///	If all properties are past (or no relevant properties are found), the function will return 0.
		///	minCard and maxCard will contain restrictions for returned property
		///
		///	Note: this function does not return inherited restrictions.
		///
		///	This call has the same behavior as GetClassPropertyByIterator, however needs to be
		///	used in case classes and/or properties are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetClassPropertyByIteratorEx")]
		public static extern Int64 GetClassPropertyByIteratorEx(Int64 model, Int64 owlClass, Int64 rdfProperty, out Int64 minCard, out Int64 maxCard);

		[DllImport(libengine, EntryPoint = "GetClassPropertyByIteratorEx")]
		public static extern Int64 GetClassPropertyByIteratorEx(Int64 model, Int64 owlClass, Int64 rdfProperty, IntPtr minCard, IntPtr maxCard);

		public static Int64 GetClassPropertyByIteratorEx(Int64 model, Int64 owlClass, Int64 rdfProperty)
		{
			return GetClassPropertyByIteratorEx(model, owlClass, rdfProperty, IntPtr.Zero, IntPtr.Zero);
		}

		/// <summary>
		///		SetClassPropertyCardinalityRestriction                  (https://rdf.bg/gkdoc/index.html?topic=SetClassPropertyCardinalityRestriction&lang=CS64)
		///
		///	This function sets the minCard and maxCard of a certain property in the context of a class.
		///	The cardinality of a property in an instance has to be between minCard and maxCard (as well 
		///	as within the cardinality restrictions as given by the property in context of any of its
		///	(indirect) parent classes).
		///	If undefined minCard and/or maxCard will be of value -1, this means
		///	for minCard that it is 0 and for maxCard it means infinity.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetClassPropertyCardinalityRestriction")]
		public static extern void SetClassPropertyCardinalityRestriction(Int64 owlClass, Int64 rdfProperty, Int64 minCard, Int64 maxCard);

		/// <summary>
		///		SetClassPropertyCardinalityRestrictionEx                (https://rdf.bg/gkdoc/index.html?topic=SetClassPropertyCardinalityRestrictionEx&lang=CS64)
		///
		///	This function sets the minCard and maxCard of a certain property in the context of a class.
		///	The cardinality of a property in an instance has to be between minCard and maxCard (as well 
		///	as within the cardinality restrictions as given by the property in context of any of its
		///	(indirect) parent classes).
		///	If undefined minCard and/or maxCard will be of value -1, this means
		///	for minCard that it is 0 and for maxCard it means infinity.
		///
		///	This call has the same behavior as SetClassPropertyCardinalityRestriction, however needs to be
		///	used in case classes or properties are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetClassPropertyCardinalityRestrictionEx")]
		public static extern void SetClassPropertyCardinalityRestrictionEx(Int64 model, Int64 owlClass, Int64 rdfProperty, Int64 minCard, Int64 maxCard);

		/// <summary>
		///		GetClassPropertyCardinalityRestriction                  (https://rdf.bg/gkdoc/index.html?topic=GetClassPropertyCardinalityRestriction&lang=CS64)
		///
		///	This function returns the minCard and maxCard of a certain
		///	property in the context of a class. The cardinality of a property in 
		///	an instance has to be between minCard and maxCard (as well as within the cardinality restrictions
		///	as given by the property in context of any of its (indirect) parent classes).
		///	If undefined minCard and/or maxCard will be of value -1, this means
		///	for minCard that it is 0 and for maxCard it means infinity.
		///
		///	Note: this function does not return inherited restrictions. The example shows how to retrieve
		///	this knowledge, as it is derived knowledge the call that used to be available is removed.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetClassPropertyCardinalityRestriction")]
		public static extern void GetClassPropertyCardinalityRestriction(Int64 owlClass, Int64 rdfProperty, out Int64 minCard, out Int64 maxCard);

		[DllImport(libengine, EntryPoint = "GetClassPropertyCardinalityRestriction")]
		public static extern void GetClassPropertyCardinalityRestriction(Int64 owlClass, Int64 rdfProperty, IntPtr minCard, IntPtr maxCard);

		/// <summary>
		///		GetClassPropertyCardinalityRestrictionEx                (https://rdf.bg/gkdoc/index.html?topic=GetClassPropertyCardinalityRestrictionEx&lang=CS64)
		///
		///	This function returns the minCard and maxCard of a certain
		///	property in the context of a class. The cardinality of a property in 
		///	an instance has to be between minCard and maxCard (as well as within the cardinality restrictions
		///	as given by the property in context of any of its (indirect) parent classes).
		///	If undefined minCard and/or maxCard will be of value -1, this means
		///	for minCard that it is 0 and for maxCard it means infinity.
		///
		///	This call has the same behavior as GetClassPropertyCardinalityRestriction, however needs to be
		///	used in case classes or properties are exchanged as a successive series of integers.
		///
		///	Note: this function does not return inherited restrictions. The example shows how to retrieve
		///	this knowledge, as it is derived knowledge the call that used to be available is removed.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetClassPropertyCardinalityRestrictionEx")]
		public static extern void GetClassPropertyCardinalityRestrictionEx(Int64 model, Int64 owlClass, Int64 rdfProperty, out Int64 minCard, out Int64 maxCard);

		[DllImport(libengine, EntryPoint = "GetClassPropertyCardinalityRestrictionEx")]
		public static extern void GetClassPropertyCardinalityRestrictionEx(Int64 model, Int64 owlClass, Int64 rdfProperty, IntPtr minCard, IntPtr maxCard);

		/// <summary>
		///		GetClassPropertyAggregatedCardinalityRestriction        (https://rdf.bg/gkdoc/index.html?topic=GetClassPropertyAggregatedCardinalityRestriction&lang=CS64)
		///
		///	This function returns the minCard and maxCard of a certain
		///	property in the context of a class. This function does return inherited restrictions.
		///	If undefined minCard and/or maxCard will be of value -1, this means
		///	for minCard that it is 0 and for maxCard it means infinity.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetClassPropertyAggregatedCardinalityRestriction")]
		public static extern void GetClassPropertyAggregatedCardinalityRestriction(Int64 owlClass, Int64 rdfProperty, out Int64 minCard, out Int64 maxCard);

		[DllImport(libengine, EntryPoint = "GetClassPropertyAggregatedCardinalityRestriction")]
		public static extern void GetClassPropertyAggregatedCardinalityRestriction(Int64 owlClass, Int64 rdfProperty, IntPtr minCard, IntPtr maxCard);

		/// <summary>
		///		GetClassPropertyAggregatedCardinalityRestrictionEx      (https://rdf.bg/gkdoc/index.html?topic=GetClassPropertyAggregatedCardinalityRestrictionEx&lang=CS64)
		///
		///	This function returns the minCard and maxCard of a certain
		///	property in the context of a class. This function does return inherited restrictions.
		///	If undefined minCard and/or maxCard will be of value -1, this means
		///	for minCard that it is 0 and for maxCard it means infinity.
		///
		///	This call has the same behavior as GetClassPropertyAggregatedCardinalityRestriction, however needs to be
		///	used in case classes or properties are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetClassPropertyAggregatedCardinalityRestrictionEx")]
		public static extern void GetClassPropertyAggregatedCardinalityRestrictionEx(Int64 model, Int64 owlClass, Int64 rdfProperty, out Int64 minCard, out Int64 maxCard);

		[DllImport(libengine, EntryPoint = "GetClassPropertyAggregatedCardinalityRestrictionEx")]
		public static extern void GetClassPropertyAggregatedCardinalityRestrictionEx(Int64 model, Int64 owlClass, Int64 rdfProperty, IntPtr minCard, IntPtr maxCard);

		/// <summary>
		///		GetGeometryClass                                        (https://rdf.bg/gkdoc/index.html?topic=GetGeometryClass&lang=CS64)
		///
		///	Returns non-zero if the owlClass is a geometry type. This call will return the input class
		///	for all classes initially available. It will return as well non-for all classes created by the
		///	user or loaded/imported through a model that (indirectly) inherit one of the
		///	original classes available. in this case it returns the original available class
		///	it inherits the behavior from.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetGeometryClass")]
		public static extern Int64 GetGeometryClass(Int64 owlClass);

		/// <summary>
		///		GetGeometryClassEx                                      (https://rdf.bg/gkdoc/index.html?topic=GetGeometryClassEx&lang=CS64)
		///
		///	Returns non-zero if the owlClass is a geometry type. This call will return the input class
		///	for all classes initially available. It will return as well non-for all classes created by the
		///	user or loaded/imported through a model that (indirectly) inherit one of the
		///	original classes available. in this case it returns the original available class
		///	it inherits the behavior from.
		///
		///	This call has the same behavior as GetGeometryClass, however needs to be
		///	used in case classes are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetGeometryClassEx")]
		public static extern Int64 GetGeometryClassEx(Int64 model, Int64 owlClass);

		/// <summary>
		///		IsClass                                                 (https://rdf.bg/gkdoc/index.html?topic=IsClass&lang=CS64)
		///
		///	Returns OwlClass if the argument rdfsResource is an actual active class in an active model. It returns 0 in all other cases,
		///	i.e. this could mean the model is already closed, the class is inactive or removed or the session is closed.
		///	It could also mean it represents a handle to another resource, for example a property, instance or model.
		/// </summary>
		[DllImport(libengine, EntryPoint = "IsClass")]
		public static extern Int64 IsClass(Int64 rdfsResource);

		//
		//  Design Tree Properties API Calls
		//

		/// <summary>
		///		CreateProperty                                          (https://rdf.bg/gkdoc/index.html?topic=CreateProperty&lang=CS64)
		///
		///	Returns a handle to an on the fly created property, however when
		///	a property with this name already exists the handle of existing property will be returned.
		///
		///	The following reasons will cause a return value of 0:
		///		-	when the name is already used for a class or instance;
		///		-	if the model input is zero or not a model handle.
		///
		///	Giving the property a name is optional, if a name is not given it will receive an automatically generated name,
		///	it's automatically generated name can change between sessions.
		/// </summary>
		[DllImport(libengine, EntryPoint = "CreateProperty")]
		public static extern Int64 CreateProperty(Int64 model, Int64 rdfPropertyType, string name);

		[DllImport(libengine, EntryPoint = "CreateProperty")]
		public static extern Int64 CreateProperty(Int64 model, Int64 rdfPropertyType, byte[] name);

		/// <summary>
		///		CreatePropertyW                                         (https://rdf.bg/gkdoc/index.html?topic=CreatePropertyW&lang=CS64)
		///
		///	Returns a handle to an on the fly created property, however when
		///	a property with this name already exists the handle of existing property will be returned.
		///
		///	The following reasons will cause a return value of 0:
		///		-	when the name is already used for a class or instance;
		///		-	if the model input is zero or not a model handle.
		///
		///	Giving the property a name is optional, if a name is not given it will receive an automatically generated name,
		///	it's automatically generated name can change between sessions.
		/// </summary>
		[DllImport(libengine, EntryPoint = "CreatePropertyW")]
		public static extern Int64 CreatePropertyW(Int64 model, Int64 rdfPropertyType, string name);

		[DllImport(libengine, EntryPoint = "CreatePropertyW")]
		public static extern Int64 CreatePropertyW(Int64 model, Int64 rdfPropertyType, byte[] name);

		/// <summary>
		///		GetPropertyByName                                       (https://rdf.bg/gkdoc/index.html?topic=GetPropertyByName&lang=CS64)
		///
		///	Returns a handle to the objectTypeProperty or dataTypeProperty as stored inside.
		///	When there is no property with such a name the return value is 0 (note that GetModellingStyle(..) can change this behavior).
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetPropertyByName")]
		public static extern Int64 GetPropertyByName(Int64 model, string name);

		[DllImport(libengine, EntryPoint = "GetPropertyByName")]
		public static extern Int64 GetPropertyByName(Int64 model, byte[] name);

		/// <summary>
		///		GetPropertyByNameW                                      (https://rdf.bg/gkdoc/index.html?topic=GetPropertyByNameW&lang=CS64)
		///
		///	Returns a handle to the objectTypeProperty or dataTypeProperty as stored inside.
		///	When there is no property with such a name the return value is 0 (note that GetModellingStyle(..) can change this behavior).
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetPropertyByNameW")]
		public static extern Int64 GetPropertyByNameW(Int64 model, string name);

		[DllImport(libengine, EntryPoint = "GetPropertyByNameW")]
		public static extern Int64 GetPropertyByNameW(Int64 model, byte[] name);

		/// <summary>
		///		GetPropertiesByIterator                                 (https://rdf.bg/gkdoc/index.html?topic=GetPropertiesByIterator&lang=CS64)
		///
		///	Returns a handle to a property.
		///	If input property is zero, the handle will point to the first relevant property.
		///	If all properties are past (or no relevant properties are found), the function will return 0.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetPropertiesByIterator")]
		public static extern Int64 GetPropertiesByIterator(Int64 model, Int64 rdfProperty);

		/// <summary>
		///		SetPropertyRangeRestriction                             (https://rdf.bg/gkdoc/index.html?topic=SetPropertyRangeRestriction&lang=CS64)
		///
		///	Sets or unsets a specific owlClass as range restriction to an property. The property is expected to
		///	be an object[property, i.e. relation.]
		///	If property is not an object property this call has no effect.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetPropertyRangeRestriction")]
		public static extern void SetPropertyRangeRestriction(Int64 rdfProperty, Int64 owlClass, Int64 setting);

		/// <summary>
		///		SetPropertyRangeRestrictionEx                           (https://rdf.bg/gkdoc/index.html?topic=SetPropertyRangeRestrictionEx&lang=CS64)
		///
		///	Sets or unsets a specific owlClass as range restriction to an property. The property is expected to
		///	be an object[property, i.e. relation.]
		///	If property is not an object property this call has no effect.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetPropertyRangeRestrictionEx")]
		public static extern void SetPropertyRangeRestrictionEx(Int64 model, Int64 rdfProperty, Int64 owlClass, Int64 setting);

		/// <summary>
		///		GetRangeRestrictionsByIterator                          (https://rdf.bg/gkdoc/index.html?topic=GetRangeRestrictionsByIterator&lang=CS64)
		///
		///	Returns the next class the property is restricted to.
		///	If input class is zero, the handle will point to the first relevant class.
		///	If all classes are past (or no relevant classes are found), the function will return 0.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetRangeRestrictionsByIterator")]
		public static extern Int64 GetRangeRestrictionsByIterator(Int64 rdfProperty, Int64 owlClass);

		/// <summary>
		///		GetRangeRestrictionsByIteratorEx                        (https://rdf.bg/gkdoc/index.html?topic=GetRangeRestrictionsByIteratorEx&lang=CS64)
		///
		///	Returns the next class the property is restricted to.
		///	If input class is zero, the handle will point to the first relevant class.
		///	If all classes are past (or no relevant classes are found), the function will return 0.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetRangeRestrictionsByIteratorEx")]
		public static extern Int64 GetRangeRestrictionsByIteratorEx(Int64 model, Int64 rdfProperty, Int64 owlClass);

		/// <summary>
		///		GetPropertyParentsByIterator                            (https://rdf.bg/gkdoc/index.html?topic=GetPropertyParentsByIterator&lang=CS64)
		///
		///	Returns the next parent of the property.
		///	If input parent is zero, the handle will point to the first relevant parent.
		///	If all parent are past (or no relevant parent are found), the function will return 0.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetPropertyParentsByIterator")]
		public static extern Int64 GetPropertyParentsByIterator(Int64 rdfProperty, Int64 parentRdfProperty);

		/// <summary>
		///		SetNameOfProperty                                       (https://rdf.bg/gkdoc/index.html?topic=SetNameOfProperty&lang=CS64)
		///
		///	Sets or updates the name of the property, it returns 0 on success.
		///
		///	Error return codes:
		///		0	successful
		///		1	argument property is incorrect (not a proper handle to an active property)
		///		2	argument name is incorrect (nullptr or zero length name)
		///		3	the name of property is locked
		///		4	name is already used by another class
		///		5	name is already used by a property
		///		6	name is already used by an instance
		///		7	undefined error
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetNameOfProperty")]
		public static extern Int64 SetNameOfProperty(Int64 rdfProperty, string name);

		[DllImport(libengine, EntryPoint = "SetNameOfProperty")]
		public static extern Int64 SetNameOfProperty(Int64 rdfProperty, byte[] name);

		/// <summary>
		///		SetNameOfPropertyW                                      (https://rdf.bg/gkdoc/index.html?topic=SetNameOfPropertyW&lang=CS64)
		///
		///	Sets or updates the name of the property, it returns 0 on success.
		///
		///	Error return codes:
		///		0	successful
		///		1	argument property is incorrect (not a proper handle to an active property)
		///		2	argument name is incorrect (nullptr or zero length name)
		///		3	the name of property is locked
		///		4	name is already used by another class
		///		5	name is already used by a property
		///		6	name is already used by an instance
		///		7	undefined error
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetNameOfPropertyW")]
		public static extern Int64 SetNameOfPropertyW(Int64 rdfProperty, string name);

		[DllImport(libengine, EntryPoint = "SetNameOfPropertyW")]
		public static extern Int64 SetNameOfPropertyW(Int64 rdfProperty, byte[] name);

		/// <summary>
		///		SetNameOfPropertyEx                                     (https://rdf.bg/gkdoc/index.html?topic=SetNameOfPropertyEx&lang=CS64)
		///
		///	Sets or updates the name of the property, it returns 0 on success.
		///
		///	Error return codes:
		///		0	successful
		///		1	argument model or property is incorrect (not a proper handle to an active property)
		///		2	argument name is incorrect (nullptr or zero length name)
		///		3	the name of property is locked
		///		4	name is already used by another class
		///		5	name is already used by a property
		///		6	name is already used by an instance
		///		7	undefined error
		///
		///	This call has the same behavior as SetNameOfProperty, however needs to be
		///	used in case properties are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetNameOfPropertyEx")]
		public static extern Int64 SetNameOfPropertyEx(Int64 model, Int64 rdfProperty, string name);

		[DllImport(libengine, EntryPoint = "SetNameOfPropertyEx")]
		public static extern Int64 SetNameOfPropertyEx(Int64 model, Int64 rdfProperty, byte[] name);

		/// <summary>
		///		SetNameOfPropertyWEx                                    (https://rdf.bg/gkdoc/index.html?topic=SetNameOfPropertyWEx&lang=CS64)
		///
		///	Sets or updates the name of the property, it returns 0 on success.
		///
		///	Error return codes:
		///		0	successful
		///		1	argument model or property is incorrect (not a proper handle to an active property)
		///		2	argument name is incorrect (nullptr or zero length name)
		///		3	the name of property is locked
		///		4	name is already used by another class
		///		5	name is already used by a property
		///		6	name is already used by an instance
		///		7	undefined error
		///
		///	This call has the same behavior as SetNameOfPropertyW, however needs to be
		///	used in case properties are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetNameOfPropertyWEx")]
		public static extern Int64 SetNameOfPropertyWEx(Int64 model, Int64 rdfProperty, string name);

		[DllImport(libengine, EntryPoint = "SetNameOfPropertyWEx")]
		public static extern Int64 SetNameOfPropertyWEx(Int64 model, Int64 rdfProperty, byte[] name);

		/// <summary>
		///		GetNameOfProperty                                       (https://rdf.bg/gkdoc/index.html?topic=GetNameOfProperty&lang=CS64)
		///
		///	Returns the name of the property, if the property does not exist it returns nullptr.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetNameOfProperty")]
		public static extern IntPtr GetNameOfProperty(Int64 rdfProperty, out IntPtr name);

		public static string GetNameOfProperty(Int64 rdfProperty)
		{
			IntPtr name = IntPtr.Zero;
			GetNameOfProperty(rdfProperty, out name);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(name) ?? string.Empty;
		}

		/// <summary>
		///		GetNameOfPropertyW                                      (https://rdf.bg/gkdoc/index.html?topic=GetNameOfPropertyW&lang=CS64)
		///
		///	Returns the name of the property, if the property does not exist it returns nullptr.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetNameOfPropertyW")]
		public static extern IntPtr GetNameOfPropertyW(Int64 rdfProperty, out IntPtr name);

		public static string GetNameOfPropertyW(Int64 rdfProperty)
		{
			IntPtr name = IntPtr.Zero;
			GetNameOfPropertyW(rdfProperty, out name);
			return System.Runtime.InteropServices.Marshal.PtrToStringUni(name) ?? string.Empty;
		}

		/// <summary>
		///		GetNameOfPropertyEx                                     (https://rdf.bg/gkdoc/index.html?topic=GetNameOfPropertyEx&lang=CS64)
		///
		///	Returns the name of the property, if the property does not exist it returns nullptr.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetNameOfPropertyEx")]
		public static extern IntPtr GetNameOfPropertyEx(Int64 model, Int64 rdfProperty, out IntPtr name);

		public static string GetNameOfPropertyEx(Int64 model, Int64 rdfProperty)
		{
			IntPtr name = IntPtr.Zero;
			GetNameOfPropertyEx(model, rdfProperty, out name);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(name) ?? string.Empty;
		}

		/// <summary>
		///		GetNameOfPropertyWEx                                    (https://rdf.bg/gkdoc/index.html?topic=GetNameOfPropertyWEx&lang=CS64)
		///
		///	Returns the name of the property, if the property does not exist it returns nullptr.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetNameOfPropertyWEx")]
		public static extern IntPtr GetNameOfPropertyWEx(Int64 model, Int64 rdfProperty, out IntPtr name);

		public static string GetNameOfPropertyWEx(Int64 model, Int64 rdfProperty)
		{
			IntPtr name = IntPtr.Zero;
			GetNameOfPropertyWEx(model, rdfProperty, out name);
			return System.Runtime.InteropServices.Marshal.PtrToStringUni(name) ?? string.Empty;
		}

		/// <summary>
		///		SetPropertyType                                         (https://rdf.bg/gkdoc/index.html?topic=SetPropertyType&lang=CS64)
		///
		///	This function sets the type of the property. This is only allowed
		///	if the type of the property was not set before.
		///
		///	The following values are possible for propertyType:
		///			OBJECTPROPERTY_TYPE				The property is an Object Property
		///			DATATYPEPROPERTY_TYPE_BOOLEAN	The property is an Datatype Property of type Boolean
		///			DATATYPEPROPERTY_TYPE_CHAR		The property is an Datatype Property of type Char
		///			DATATYPEPROPERTY_TYPE_INTEGER	The property is an Datatype Property of type Integer
		///			DATATYPEPROPERTY_TYPE_DOUBLE	The property is an Datatype Property of type Double
		///	The return value of this call is GetPropertyType/Ex applied after applying
		///	the type, normally this corresponds with the propertyType requested
		///	to be set unless the property already has a different propertyType set before.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetPropertyType")]
		public static extern Int64 SetPropertyType(Int64 rdfProperty, Int64 propertyType);

		/// <summary>
		///		SetPropertyTypeEx                                       (https://rdf.bg/gkdoc/index.html?topic=SetPropertyTypeEx&lang=CS64)
		///
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetPropertyTypeEx")]
		public static extern Int64 SetPropertyTypeEx(Int64 model, Int64 rdfProperty, Int64 propertyType);

		/// <summary>
		///		GetPropertyType                                         (https://rdf.bg/gkdoc/index.html?topic=GetPropertyType&lang=CS64)
		///
		///	This function returns the type of the property.
		///	The following return values are possible:
		///		0								The property is not defined yet
		///		OBJECTPROPERTY_TYPE				The property is an Object Property
		///		DATATYPEPROPERTY_TYPE_BOOLEAN	The property is an Datatype Property of type Boolean
		///		DATATYPEPROPERTY_TYPE_CHAR		The property is an Datatype Property of type Char
		///		DATATYPEPROPERTY_TYPE_INTEGER	The property is an Datatype Property of type Integer
		///		DATATYPEPROPERTY_TYPE_DOUBLE	The property is an Datatype Property of type Double
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetPropertyType")]
		public static extern Int64 GetPropertyType(Int64 rdfProperty);

		/// <summary>
		///		GetPropertyTypeEx                                       (https://rdf.bg/gkdoc/index.html?topic=GetPropertyTypeEx&lang=CS64)
		///
		///	This call has the same behavior as GetPropertyType, however needs to be
		///	used in case properties are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetPropertyTypeEx")]
		public static extern Int64 GetPropertyTypeEx(Int64 model, Int64 rdfProperty);

		/// <summary>
		///		RemoveProperty                                          (https://rdf.bg/gkdoc/index.html?topic=RemoveProperty&lang=CS64)
		///
		///	Removes property from model.
		///
		///	Return codes:
		///		0	successful
		///		1	argument property is invalid (wrong type or embedded property)
		///		2	another property is dependent on the property to be deleted (for example through an inheritance relation)
		///		3	an instance has a non-zero cardinality for the property to be deleted
		///		4	undefined error
		/// </summary>
		[DllImport(libengine, EntryPoint = "RemoveProperty")]
		public static extern Int64 RemoveProperty(Int64 rdfProperty);

		/// <summary>
		///		RemovePropertyEx                                        (https://rdf.bg/gkdoc/index.html?topic=RemovePropertyEx&lang=CS64)
		///
		///	Removes property from model.
		///	This call has the same behavior as RemoveProperty, however needs to be
		///	used in case properties are exchanged as a successive series of integers.
		///
		///	Return codes:
		///		0	successful
		///		1	argument property is invalid (wrong type or embedded property)
		///		2	another property is dependent on the property to be deleted (for example through an inheritance relation)
		///		3	an instance has a non-zero cardinality for the property to be deleted
		///		4	undefined error
		/// </summary>
		[DllImport(libengine, EntryPoint = "RemovePropertyEx")]
		public static extern Int64 RemovePropertyEx(Int64 model, Int64 rdfProperty);

		/// <summary>
		///		IsProperty                                              (https://rdf.bg/gkdoc/index.html?topic=IsProperty&lang=CS64)
		///
		///	Returns property if the argument rdfsResource is an actual active property in an active model. It returns 0 in all other cases,
		///	i.e. this could mean the model is already closed, the property is inactive or removed or the session is closed.
		///	It could also mean it represents a handle to another resource, for example a class, instance or model.
		/// </summary>
		[DllImport(libengine, EntryPoint = "IsProperty")]
		public static extern Int64 IsProperty(Int64 rdfsResource);

		//
		//  Design Tree Instances API Calls
		//

		/// <summary>
		///		CreateInstance                                          (https://rdf.bg/gkdoc/index.html?topic=CreateInstance&lang=CS64)
		///
		///	Returns a handle to an on the fly created instance.
		///	If the owlClass input is zero or not a class handle 0 will be returned,
		/// </summary>
		[DllImport(libengine, EntryPoint = "CreateInstance")]
		public static extern Int64 CreateInstance(Int64 owlClass, string name);

		[DllImport(libengine, EntryPoint = "CreateInstance")]
		public static extern Int64 CreateInstance(Int64 owlClass, byte[] name);

		public static Int64 CreateInstance(Int64 owlClass)
		{
			string name = string.Empty;
			return CreateInstance(owlClass, name);
		}

		/// <summary>
		///		CreateInstanceW                                         (https://rdf.bg/gkdoc/index.html?topic=CreateInstanceW&lang=CS64)
		///
		///	Returns a handle to an on the fly created instance.
		///	If the owlClass input is zero or not a class handle 0 will be returned,
		/// </summary>
		[DllImport(libengine, EntryPoint = "CreateInstanceW")]
		public static extern Int64 CreateInstanceW(Int64 owlClass, string name);

		[DllImport(libengine, EntryPoint = "CreateInstanceW")]
		public static extern Int64 CreateInstanceW(Int64 owlClass, byte[] name);

		public static Int64 CreateInstanceW(Int64 owlClass)
		{
			string name = string.Empty;
			return CreateInstanceW(owlClass, name);
		}

		/// <summary>
		///		CreateInstanceEx                                        (https://rdf.bg/gkdoc/index.html?topic=CreateInstanceEx&lang=CS64)
		///
		///	Returns a handle to an on the fly created instance.
		///	If the owlClass input is zero or not a class handle 0 will be returned,
		/// </summary>
		[DllImport(libengine, EntryPoint = "CreateInstanceEx")]
		public static extern Int64 CreateInstanceEx(Int64 model, Int64 owlClass, string name);

		[DllImport(libengine, EntryPoint = "CreateInstanceEx")]
		public static extern Int64 CreateInstanceEx(Int64 model, Int64 owlClass, byte[] name);

		public static Int64 CreateInstanceEx(Int64 model, Int64 owlClass)
		{
			string name = string.Empty;
			return CreateInstanceEx(model, owlClass, name);
		}

		/// <summary>
		///		CreateInstanceWEx                                       (https://rdf.bg/gkdoc/index.html?topic=CreateInstanceWEx&lang=CS64)
		///
		///	Returns a handle to an on the fly created instance.
		///	If the owlClass input is zero or not a class handle 0 will be returned,
		/// </summary>
		[DllImport(libengine, EntryPoint = "CreateInstanceWEx")]
		public static extern Int64 CreateInstanceWEx(Int64 model, Int64 owlClass, string name);

		[DllImport(libengine, EntryPoint = "CreateInstanceWEx")]
		public static extern Int64 CreateInstanceWEx(Int64 model, Int64 owlClass, byte[] name);

		public static Int64 CreateInstanceWEx(Int64 model, Int64 owlClass)
		{
			string name = string.Empty;
			return CreateInstanceWEx(model, owlClass, name);
		}

		/// <summary>
		///		GetInstancesByIterator                                  (https://rdf.bg/gkdoc/index.html?topic=GetInstancesByIterator&lang=CS64)
		///
		///	Returns a handle to an instance.
		///	If input instance is zero, the handle will point to the first relevant instance.
		///	If all instances are past (or no relevant instances are found), the function will return 0.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInstancesByIterator")]
		public static extern Int64 GetInstancesByIterator(Int64 model, Int64 owlInstance);

		/// <summary>
		///		GetInstanceClass                                        (https://rdf.bg/gkdoc/index.html?topic=GetInstanceClass&lang=CS64)
		///
		///	Returns the handle to the class of which the instance is instantiated. In case the instance 
		///	is instantiated on more than one class it will return 0.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInstanceClass")]
		public static extern Int64 GetInstanceClass(Int64 owlInstance);

		/// <summary>
		///		GetInstanceClassEx                                      (https://rdf.bg/gkdoc/index.html?topic=GetInstanceClassEx&lang=CS64)
		///
		///	Returns the handle to the class of which the instance is instantiated. In case the instance 
		///	is instantiated on more than one class it will return 0.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInstanceClassEx")]
		public static extern Int64 GetInstanceClassEx(Int64 model, Int64 owlInstance);

		/// <summary>
		///		GetInstanceClassByIterator                              (https://rdf.bg/gkdoc/index.html?topic=GetInstanceClassByIterator&lang=CS64)
		///
		///	Iterates over the classes the instance is instantiated from.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInstanceClassByIterator")]
		public static extern Int64 GetInstanceClassByIterator(Int64 owlInstance, Int64 owlClass);

		/// <summary>
		///		GetInstanceClassByIteratorEx                            (https://rdf.bg/gkdoc/index.html?topic=GetInstanceClassByIteratorEx&lang=CS64)
		///
		///	Iterates over the classes the instance is instantiated from.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInstanceClassByIteratorEx")]
		public static extern Int64 GetInstanceClassByIteratorEx(Int64 model, Int64 owlInstance, Int64 owlClass);

		/// <summary>
		///		GetInstancePropertyCardinalityRestriction               (https://rdf.bg/gkdoc/index.html?topic=GetInstancePropertyCardinalityRestriction&lang=CS64)
		///
		///	...
		/// </summary>
		public static void GetInstancePropertyCardinalityRestriction(Int64 owlInstance, Int64 rdfProperty, out Int64 minCard, out Int64 maxCard)
		{
			Int64	owlClass = GetInstanceClassByIterator(owlInstance, 0);

			GetClassPropertyCardinalityRestriction(
					owlClass,
					rdfProperty,
					out minCard,
					out maxCard
				);

			owlClass = GetInstanceClassByIterator(owlInstance, owlClass);
			while (owlClass != 0)
			{
				Int64	myMinCard = -1,
						myMaxCard = -1;

				GetClassPropertyCardinalityRestriction(
						owlClass,
						rdfProperty,
						out myMinCard,
						out myMaxCard
					);

				if (minCard < myMinCard)
					minCard = myMinCard;

				if (myMaxCard >= 0 &&
					(maxCard == -1 || maxCard > myMaxCard))
					maxCard = myMaxCard;

				owlClass = GetInstanceClassByIterator(owlInstance, owlClass);
			}
		}

		/// <summary>
		///		GetInstanceGeometryClass                                (https://rdf.bg/gkdoc/index.html?topic=GetInstanceGeometryClass&lang=CS64)
		///
		///	If one of the classes this instance is instantiated from or one of its parents is a geometry class,
		///	this class is returned. In all other cases the return value is 0.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInstanceGeometryClass")]
		public static extern Int64 GetInstanceGeometryClass(Int64 owlInstance);

		/// <summary>
		///		GetInstanceGeometryClassEx                              (https://rdf.bg/gkdoc/index.html?topic=GetInstanceGeometryClassEx&lang=CS64)
		///
		///	If one of the classes this instance is instantiated from or one of its parents is a geometry class,
		///	this class is returned. In all other cases the return value is 0.
		///
		///	This call has the same behavior as SetNameOfInstance, however needs to be
		///	used in case instance are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInstanceGeometryClassEx")]
		public static extern Int64 GetInstanceGeometryClassEx(Int64 model, Int64 owlInstance);

		/// <summary>
		///		SetInstanceClass                                        (https://rdf.bg/gkdoc/index.html?topic=SetInstanceClass&lang=CS64)
		///
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetInstanceClass")]
		public static extern Int64 SetInstanceClass(Int64 owlInstance, Int64 owlClass);

		/// <summary>
		///		SetInstanceClassEx                                      (https://rdf.bg/gkdoc/index.html?topic=SetInstanceClassEx&lang=CS64)
		///
		///	In case the instance is not yet (indirectly) defined as an instance of this class, the instance will
		///	be an instance of this class as well as the existing classes.
		///
		///	In case the instance dependency on classes has changed this function will return the instance given as input.
		///
		///	This call has the same behavior as SetInstanceClass, however needs to be
		///	used in case instance or class are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetInstanceClassEx")]
		public static extern Int64 SetInstanceClassEx(Int64 model, Int64 owlInstance, Int64 owlClass);

		/// <summary>
		///		UnsetInstanceClass                                      (https://rdf.bg/gkdoc/index.html?topic=UnsetInstanceClass&lang=CS64)
		///
		///	In case the instance is a direct instance of this class, the instance will not
		///	be an instance of this class anymore, if there are no classes left it automatically becomes an instance of Thing.
		///
		///	In case the instance dependency on classes has changed this function will return the instance given as input.
		/// </summary>
		[DllImport(libengine, EntryPoint = "UnsetInstanceClass")]
		public static extern Int64 UnsetInstanceClass(Int64 owlInstance, Int64 owlClass);

		/// <summary>
		///		UnsetInstanceClassEx                                    (https://rdf.bg/gkdoc/index.html?topic=UnsetInstanceClassEx&lang=CS64)
		///
		///	In case the instance is a direct instance of this class, the instance will not
		///	be an instance of this class anymore, if there are no classes left it automatically becomes an instance of Thing.
		///
		///	In case the instance dependency on classes has changed this function will return the instance given as input.
		///
		///	This call has the same behavior as UnsetInstanceClass, however needs to be
		///	used in case instance or class are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "UnsetInstanceClassEx")]
		public static extern Int64 UnsetInstanceClassEx(Int64 model, Int64 owlInstance, Int64 owlClass);

		/// <summary>
		///		GetInstancePropertyByIterator                           (https://rdf.bg/gkdoc/index.html?topic=GetInstancePropertyByIterator&lang=CS64)
		///
		///	Returns a handle to the objectTypeProperty or dataTypeProperty connected to
		///	the instance, class or model. This property can also contain a value, but for example also
		///	the knowledge about cardinality restrictions in the context of this instance's class
		///	and the exact cardinality in context of its instance.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInstancePropertyByIterator")]
		public static extern Int64 GetInstancePropertyByIterator(Int64 rdfsResource, Int64 rdfProperty);

		/// <summary>
		///		GetInstancePropertyByIteratorEx                         (https://rdf.bg/gkdoc/index.html?topic=GetInstancePropertyByIteratorEx&lang=CS64)
		///
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInstancePropertyByIteratorEx")]
		public static extern Int64 GetInstancePropertyByIteratorEx(Int64 model, Int64 owlInstance, Int64 rdfProperty);

		/// <summary>
		///		GetInstanceInverseReferencesByIterator                  (https://rdf.bg/gkdoc/index.html?topic=GetInstanceInverseReferencesByIterator&lang=CS64)
		///
		///	Returns a handle to the owlInstances referring this instance
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInstanceInverseReferencesByIterator")]
		public static extern Int64 GetInstanceInverseReferencesByIterator(Int64 owlInstance, Int64 referencingOwlInstance);

		/// <summary>
		///		GetInstanceReferencesByIterator                         (https://rdf.bg/gkdoc/index.html?topic=GetInstanceReferencesByIterator&lang=CS64)
		///
		///	Returns a handle to the owlInstance referred by this instance
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetInstanceReferencesByIterator")]
		public static extern Int64 GetInstanceReferencesByIterator(Int64 owlInstance, Int64 referencedOwlInstance);

		/// <summary>
		///		ConsolidateInstanceTree                                 (https://rdf.bg/gkdoc/index.html?topic=ConsolidateInstanceTree&lang=CS64)
		///
		///	All technically unnecessary structures within the tree referenced by the owlInstance will be removed.
		///	These structures could be relevant for semantical representation, such semantic meaning is lost. The resulting
		///	geometry will however be the same.
		/// </summary>
		[DllImport(libengine, EntryPoint = "ConsolidateInstanceTree")]
		public static extern Int64 ConsolidateInstanceTree(Int64 owlInstance);

		/// <summary>
		///		SetNameOfInstance                                       (https://rdf.bg/gkdoc/index.html?topic=SetNameOfInstance&lang=CS64)
		///
		///	Sets or updates the name of the instance, it returns 0 on success.
		///
		///	Error return codes:
		///		0	successful
		///		1	argument owlInstance is incorrect (not a proper handle to an active instance)
		///		2	argument name is incorrect (nullptr or zero length name)
		///		3	the name of instance is locked
		///		4	name is already used by another class
		///		5	name is already used by a property
		///		6	name is already used by an instance
		///		7	undefined error
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetNameOfInstance")]
		public static extern Int64 SetNameOfInstance(Int64 owlInstance, string name);

		[DllImport(libengine, EntryPoint = "SetNameOfInstance")]
		public static extern Int64 SetNameOfInstance(Int64 owlInstance, byte[] name);

		/// <summary>
		///		SetNameOfInstanceW                                      (https://rdf.bg/gkdoc/index.html?topic=SetNameOfInstanceW&lang=CS64)
		///
		///	Sets or updates the name of the instance, it returns 0 on success.
		///
		///	Error return codes:
		///		0	successful
		///		1	argument owlInstance is incorrect (not a proper handle to an active instance)
		///		2	argument name is incorrect (nullptr or zero length name)
		///		3	the name of instance is locked
		///		4	name is already used by another class
		///		5	name is already used by a property
		///		6	name is already used by an instance
		///		7	undefined error
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetNameOfInstanceW")]
		public static extern Int64 SetNameOfInstanceW(Int64 owlInstance, string name);

		[DllImport(libengine, EntryPoint = "SetNameOfInstanceW")]
		public static extern Int64 SetNameOfInstanceW(Int64 owlInstance, byte[] name);

		/// <summary>
		///		SetNameOfInstanceEx                                     (https://rdf.bg/gkdoc/index.html?topic=SetNameOfInstanceEx&lang=CS64)
		///
		///	Sets or updates the name of the instance, it returns 0 on success.
		///
		///	Error return codes:
		///		0	successful
		///		1	argument model or owlInstance is incorrect (not a proper handle to an active instance)
		///		2	argument name is incorrect (nullptr or zero length name)
		///		3	the name of instance is locked
		///		4	name is already used by another class
		///		5	name is already used by a property
		///		6	name is already used by an instance
		///		7	undefined error
		///
		///	This call has the same behavior as SetNameOfInstance, however needs to be
		///	used in case instance are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetNameOfInstanceEx")]
		public static extern Int64 SetNameOfInstanceEx(Int64 model, Int64 owlInstance, string name);

		[DllImport(libengine, EntryPoint = "SetNameOfInstanceEx")]
		public static extern Int64 SetNameOfInstanceEx(Int64 model, Int64 owlInstance, byte[] name);

		/// <summary>
		///		SetNameOfInstanceWEx                                    (https://rdf.bg/gkdoc/index.html?topic=SetNameOfInstanceWEx&lang=CS64)
		///
		///	Sets or updates the name of the instance, it returns 0 on success.
		///
		///	Error return codes:
		///		0	successful
		///		1	argument model or owlInstance is incorrect (not a proper handle to an active instance)
		///		2	argument name is incorrect (nullptr or zero length name)
		///		3	the name of instance is locked
		///		4	name is already used by another class
		///		5	name is already used by a property
		///		6	name is already used by an instance
		///		7	undefined error
		///
		///	This call has the same behavior as SetNameOfInstanceW, however needs to be
		///	used in case instances are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetNameOfInstanceWEx")]
		public static extern Int64 SetNameOfInstanceWEx(Int64 model, Int64 owlInstance, string name);

		[DllImport(libengine, EntryPoint = "SetNameOfInstanceWEx")]
		public static extern Int64 SetNameOfInstanceWEx(Int64 model, Int64 owlInstance, byte[] name);

		/// <summary>
		///		GetNameOfInstance                                       (https://rdf.bg/gkdoc/index.html?topic=GetNameOfInstance&lang=CS64)
		///
		///	Returns the name of the instance, if the instance does not exist it returns nullptr.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetNameOfInstance")]
		public static extern IntPtr GetNameOfInstance(Int64 owlInstance, out IntPtr name);

		public static string GetNameOfInstance(Int64 owlInstance)
		{
			IntPtr name = IntPtr.Zero;
			GetNameOfInstance(owlInstance, out name);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(name) ?? string.Empty;
		}

		/// <summary>
		///		GetNameOfInstanceW                                      (https://rdf.bg/gkdoc/index.html?topic=GetNameOfInstanceW&lang=CS64)
		///
		///	Returns the name of the instance, if the instance does not exist it returns nullptr.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetNameOfInstanceW")]
		public static extern IntPtr GetNameOfInstanceW(Int64 owlInstance, out IntPtr name);

		public static string GetNameOfInstanceW(Int64 owlInstance)
		{
			IntPtr name = IntPtr.Zero;
			GetNameOfInstanceW(owlInstance, out name);
			return System.Runtime.InteropServices.Marshal.PtrToStringUni(name) ?? string.Empty;
		}

		/// <summary>
		///		GetNameOfInstanceEx                                     (https://rdf.bg/gkdoc/index.html?topic=GetNameOfInstanceEx&lang=CS64)
		///
		///	Returns the name of the instance, if the instance does not exist it returns nullptr.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetNameOfInstanceEx")]
		public static extern IntPtr GetNameOfInstanceEx(Int64 model, Int64 owlInstance, out IntPtr name);

		public static string GetNameOfInstanceEx(Int64 model, Int64 owlInstance)
		{
			IntPtr name = IntPtr.Zero;
			GetNameOfInstanceEx(model, owlInstance, out name);
			return System.Runtime.InteropServices.Marshal.PtrToStringAnsi(name) ?? string.Empty;
		}

		/// <summary>
		///		GetNameOfInstanceWEx                                    (https://rdf.bg/gkdoc/index.html?topic=GetNameOfInstanceWEx&lang=CS64)
		///
		///	Returns the name of the instance, if the instance does not exist it returns nullptr.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetNameOfInstanceWEx")]
		public static extern IntPtr GetNameOfInstanceWEx(Int64 model, Int64 owlInstance, out IntPtr name);

		public static string GetNameOfInstanceWEx(Int64 model, Int64 owlInstance)
		{
			IntPtr name = IntPtr.Zero;
			GetNameOfInstanceWEx(model, owlInstance, out name);
			return System.Runtime.InteropServices.Marshal.PtrToStringUni(name) ?? string.Empty;
		}

		/// <summary>
		///		SetDatatypeProperty                                     (https://rdf.bg/gkdoc/index.html?topic=SetDatatypeProperty&lang=CS64)
		///
		///	This function sets the value(s) of a certain datatypeTypeProperty of an instance, class or model.
		///	The value of card gives the actual card of the values list.
		///	The list values of undefined (void) items is a list of booleans, chars, integers
		///	or doubles, this list has a length as given in the values card. The actual used type
		///	is given by the definition of the dataTypeProperty.
		///	The return value always should be 0, if not something is wrong in the way this property is called.
		///
		///	Note: the client application needs to make sure the cardinality of
		///		  the property is within the boundaries.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetDatatypeProperty")]
		public static extern Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, ref byte values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDatatypeProperty")]
		public static extern Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, byte[] values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDatatypeProperty")]
		public static extern Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, ref Int64 values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDatatypeProperty")]
		public static extern Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, Int64[] values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDatatypeProperty")]
		public static extern Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, ref double values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDatatypeProperty")]
		public static extern Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, double[] values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDatatypeProperty")]
		public static extern Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, ref string values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDatatypeProperty")]
		public static extern Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, string[] values, Int64 card);

		public static Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, [param: MarshalAs(UnmanagedType.U1)] bool value)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_BOOLEAN);
			const Int64 card = 1;
			byte value_inByte = Convert.ToByte(value);
			return SetDatatypeProperty(rdfsResource, owlDatatypeProperty, ref value_inByte, card);
		}

		public static Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, byte value)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_BYTE);
			const Int64 card = 1;
			return SetDatatypeProperty(rdfsResource, owlDatatypeProperty, ref value, card);
		}

		public static Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, Int64 value)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_INTEGER);
			const Int64 card = 1;
			return SetDatatypeProperty(rdfsResource, owlDatatypeProperty, ref value, card);
		}

		public static Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, double value)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_DOUBLE);
			const Int64 card = 1;
			return SetDatatypeProperty(rdfsResource, owlDatatypeProperty, ref value, card);
		}

		public static Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, string value)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_CHAR);
			const Int64 card = 1;
			return SetDatatypeProperty(rdfsResource, owlDatatypeProperty, ref value, card);
		}

		public static Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, [param: MarshalAs(UnmanagedType.U1)] bool[] values)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_BOOLEAN);
			Int64 card = values.Length;
			byte[] values_inByte = values.Select((v) =>
				{
					return Convert.ToByte(v);
				}).ToArray();
			return SetDatatypeProperty(rdfsResource, owlDatatypeProperty, values_inByte, card);
		}

		public static Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, byte[] values)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_BYTE);
			Int64 card = values.Length;
			return SetDatatypeProperty(rdfsResource, owlDatatypeProperty, values, card);
		}

		public static Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, Int64[] values)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_INTEGER);
			Int64 card = values.Length;
			return SetDatatypeProperty(rdfsResource, owlDatatypeProperty, values, card);
		}

		public static Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, double[] values)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_DOUBLE);
			Int64 card = values.Length;
			return SetDatatypeProperty(rdfsResource, owlDatatypeProperty, values, card);
		}

		public static Int64 SetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, string[] values)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_CHAR);
			Int64 card = values.Length;
			return SetDatatypeProperty(rdfsResource, owlDatatypeProperty, values, card);
		}

		/// <summary>
		///		SetDatatypePropertyEx                                   (https://rdf.bg/gkdoc/index.html?topic=SetDatatypePropertyEx&lang=CS64)
		///
		///	This function sets the value(s) of a certain datatypeTypeProperty
		///	in the context of an instance.
		///	The value of card gives the actual card of the values list.
		///	The list values of undefined (void) items is a list of booleans, chars, integers
		///	or doubles, this list has a length as given in the values card. The actual used type
		///	is given by the definition of the dataTypeProperty.
		///	The return value always should be 0, if not something is wrong in the way this property is called.
		///
		///	This call has the same behavior as SetDatatypeProperty, however needs to be
		///	used in case properties are exchanged as a successive series of integers.
		///
		///	Note: the client application needs to make sure the cardinality of
		///		  the property is within the boundaries.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetDatatypePropertyEx")]
		public static extern Int64 SetDatatypePropertyEx(Int64 model, Int64 rdfsResource, Int64 owlDatatypeProperty, ref byte values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDatatypePropertyEx")]
		public static extern Int64 SetDatatypePropertyEx(Int64 model, Int64 rdfsResource, Int64 owlDatatypeProperty, byte[] values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDatatypePropertyEx")]
		public static extern Int64 SetDatatypePropertyEx(Int64 model, Int64 rdfsResource, Int64 owlDatatypeProperty, ref Int64 values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDatatypePropertyEx")]
		public static extern Int64 SetDatatypePropertyEx(Int64 model, Int64 rdfsResource, Int64 owlDatatypeProperty, Int64[] values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDatatypePropertyEx")]
		public static extern Int64 SetDatatypePropertyEx(Int64 model, Int64 rdfsResource, Int64 owlDatatypeProperty, ref double values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDatatypePropertyEx")]
		public static extern Int64 SetDatatypePropertyEx(Int64 model, Int64 rdfsResource, Int64 owlDatatypeProperty, double[] values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDatatypePropertyEx")]
		public static extern Int64 SetDatatypePropertyEx(Int64 model, Int64 rdfsResource, Int64 owlDatatypeProperty, ref string values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDatatypePropertyEx")]
		public static extern Int64 SetDatatypePropertyEx(Int64 model, Int64 rdfsResource, Int64 owlDatatypeProperty, string[] values, Int64 card);

		/// <summary>
		///		GetDatatypeProperty                                     (https://rdf.bg/gkdoc/index.html?topic=GetDatatypeProperty&lang=CS64)
		///
		///	This function gets the value(s) of a certain datatypeTypeProperty of an instance, class or model.
		///	The value of card gives the actual card of the values list.
		///	The list values of undefined (void) items is a list of booleans, chars, integers
		///	or doubles, this list has a length as given in the value card. The actual used type
		///	is given by the definition of the dataTypeProperty.
		///	The return value always should be 0, if not something is wrong in the way this property is called.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetDatatypeProperty")]
		public static extern Int64 GetDatatypeProperty(Int64 rdfsResource, Int64 owlDatatypeProperty, out IntPtr values, out Int64 card);

		[return: MarshalAs(UnmanagedType.U1)]
		public static bool[]? GetDatatypeProperty_inBool(Int64 rdfsResource, Int64 owlDatatypeProperty)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_BOOLEAN);

			Int64 card = 0;
			IntPtr valuesPtr = IntPtr.Zero;
			GetDatatypeProperty(rdfsResource, owlDatatypeProperty, out valuesPtr, out card);

			if (card > 0)
			{
				byte[] values_inByte = new byte[card];
				System.Runtime.InteropServices.Marshal.Copy(valuesPtr, values_inByte, 0, (int) card);
				bool[] values = values_inByte.Select((v) =>
				{
					return v != 0;
				}).ToArray();
				return values;
			}

			return null;
		}

		public static byte[]? GetDatatypeProperty_inByte(Int64 rdfsResource, Int64 owlDatatypeProperty)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_BYTE);

			Int64 card = 0;
			IntPtr valuesPtr = IntPtr.Zero;
			GetDatatypeProperty(rdfsResource, owlDatatypeProperty, out valuesPtr, out card);

			if (card > 0)
			{
				byte[] values = new byte[card];
				System.Runtime.InteropServices.Marshal.Copy(valuesPtr, values, 0, (int) card);
				return values;
			}

			return null;
		}

		public static Int64[]? GetDatatypeProperty_inInt64(Int64 rdfsResource, Int64 owlDatatypeProperty)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_INTEGER);

			Int64 card = 0;
			IntPtr valuesPtr = IntPtr.Zero;
			GetDatatypeProperty(rdfsResource, owlDatatypeProperty, out valuesPtr, out card);

			if (card > 0)
			{
				Int64[] values = new Int64[card];
				System.Runtime.InteropServices.Marshal.Copy(valuesPtr, values, 0, (int) card);
				return values;
			}

			return null;
		}

		public static double[]? GetDatatypeProperty_inDouble(Int64 rdfsResource, Int64 owlDatatypeProperty)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_DOUBLE);

			Int64 card = 0;
			IntPtr valuesPtr = IntPtr.Zero;
			GetDatatypeProperty(rdfsResource, owlDatatypeProperty, out valuesPtr, out card);

			if (card > 0)
			{
				double[] values = new double[card];
				System.Runtime.InteropServices.Marshal.Copy(valuesPtr, values, 0, (int) card);
				return values;
			}

			return null;
		}

		public static string[]? GetDatatypeProperty_inString(Int64 rdfsResource, Int64 owlDatatypeProperty)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlDatatypeProperty) == DATATYPEPROPERTY_TYPE_CHAR);

			Int64 card = 0;
			IntPtr valuesPtr = IntPtr.Zero;
			GetDatatypeProperty(rdfsResource, owlDatatypeProperty, out valuesPtr, out card);

			if (card > 0)
			{
				IntPtr[] valuesRef = new IntPtr[card];
				System.Runtime.InteropServices.Marshal.Copy(valuesPtr, valuesRef, 0, (int) card);

				string[] values = new string[card];
				for (int i = 0; i < (int) card; i++)
				{
					values[i] = System.Runtime.InteropServices.Marshal.PtrToStringAnsi(valuesRef[i]) ?? string.Empty;
				}

				return values;
			}

			return null;
		}

		/// <summary>
		///		GetDatatypePropertyEx                                   (https://rdf.bg/gkdoc/index.html?topic=GetDatatypePropertyEx&lang=CS64)
		///
		///	This function gets the value(s) of a certain datatypeTypeProperty
		///	in the context of an instance.
		///	The value of card gives the actual card of the values list.
		///	The list values of undefined (void) items is a list of booleans, chars, integers
		///	or doubles, this list has a length as given in the value card. The actual used type
		///	is given by the definition of the dataTypeProperty.
		///	The return value always should be 0, if not something is wrong in the way this property is called.
		///
		///	This call has the same behavior as GetDatatypeProperty, however needs to be
		///	used in case properties are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetDatatypePropertyEx")]
		public static extern Int64 GetDatatypePropertyEx(Int64 model, Int64 rdfsResource, Int64 owlDatatypeProperty, out IntPtr values, out Int64 card);

		/// <summary>
		///		SetObjectProperty                                       (https://rdf.bg/gkdoc/index.html?topic=SetObjectProperty&lang=CS64)
		///
		///	This function sets the value(s) of a certain objectTypeProperty of an instance, class or model.
		///	A value can be OwlInstance, OwlClass, RdfProperty, OwlObjectProperty or OwlDatatypeProperty.
		///	The value of card gives the actual card of the values list.
		///	The list values of integers is a list of handles to instances, this list
		///	has a length as given in the values card.
		///	The return value always should be 0, if not something is wrong in the way this property is called.
		///
		///	Note: the client application needs to make sure the cardinality of
		///		  the property is within the boundaries.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetObjectProperty")]
		public static extern Int64 SetObjectProperty(Int64 rdfsResource, Int64 owlObjectProperty, ref Int64 values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetObjectProperty")]
		public static extern Int64 SetObjectProperty(Int64 rdfsResource, Int64 owlObjectProperty, Int64[] values, Int64 card);

		public static Int64 SetObjectProperty(Int64 rdfsResource, Int64 owlObjectProperty, Int64 value)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlObjectProperty) == OBJECTPROPERTY_TYPE);
			const Int64	card = 1;
			return SetObjectProperty(rdfsResource, owlObjectProperty, ref value, card);
		}

		public static Int64 SetObjectProperty(Int64 rdfsResource, Int64 owlObjectProperty, Int64[] values)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlObjectProperty) == OBJECTPROPERTY_TYPE);
			Int64 card = values.Length;
			return SetObjectProperty(rdfsResource, owlObjectProperty, values, card);
		}

		/// <summary>
		///		SetObjectPropertyEx                                     (https://rdf.bg/gkdoc/index.html?topic=SetObjectPropertyEx&lang=CS64)
		///
		///	This function sets the value(s) of a certain objectTypeProperty
		///	in the context of an instance.
		///	The value of card gives the actual card of the values list.
		///	The list values of integers is a list of handles to instances, this list
		///	has a length as given in the values card.
		///	The return value always should be 0, if not something is wrong in the way this property is called.
		///
		///	This call has the same behavior as SetObjectProperty, however needs to be
		///	used in case properties are exchanged as a successive series of integers.
		///
		///	Note: the client application needs to make sure the cardinality of
		///		  the property is within the boundaries.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetObjectPropertyEx")]
		public static extern Int64 SetObjectPropertyEx(Int64 model, Int64 rdfsResource, Int64 owlObjectProperty, ref Int64 values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetObjectPropertyEx")]
		public static extern Int64 SetObjectPropertyEx(Int64 model, Int64 rdfsResource, Int64 owlObjectProperty, Int64[] values, Int64 card);

		/// <summary>
		///		GetObjectProperty                                       (https://rdf.bg/gkdoc/index.html?topic=GetObjectProperty&lang=CS64)
		///
		///	This function gets the value(s) of a certain property of an instance, class or model.
		///	The value of card gives the actual card of the values list.
		///	The list values of integers is a list of handles to instance, classe or property, this list
		///	has a length as given in the value card.
		///	Caller should not dispose the list
		///	The return value always should be 0, if not something is wrong in the way this property is called.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetObjectProperty")]
		public static extern Int64 GetObjectProperty(Int64 rdfsResource, Int64 owlObjectProperty, out IntPtr values, out Int64 card);

		public static Int64[]? GetObjectProperty(Int64 rdfsResource, Int64 owlObjectProperty)
		{
			System.Diagnostics.Debug.Assert(GetPropertyType(owlObjectProperty) == OBJECTPROPERTY_TYPE);

			Int64 card = 0;
			IntPtr valuesPtr = IntPtr.Zero;
			GetObjectProperty(rdfsResource, owlObjectProperty, out valuesPtr, out card);

			if (card > 0)
			{
				Int64[] values = new Int64[card];
				System.Runtime.InteropServices.Marshal.Copy(valuesPtr, values, 0, (int) card);
				return values;
			}

			return null;
		}

		/// <summary>
		///		GetObjectPropertyEx                                     (https://rdf.bg/gkdoc/index.html?topic=GetObjectPropertyEx&lang=CS64)
		///
		///	This function gets the value(s) of a certain property
		///	in the context of an instance.
		///	The value of card gives the actual card of the values list.
		///	The list values of integers is a list of handles to instances, this list
		///	has a length as given in the values card.
		///	The return value always should be 0, if not something is wrong in the way this property is called.
		///
		///	This call has the same behavior as GetObjectProperty, however needs to be
		///	used in case properties are exchanged as a successive series of integers.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetObjectPropertyEx")]
		public static extern Int64 GetObjectPropertyEx(Int64 model, Int64 rdfsResource, Int64 owlObjectProperty, out IntPtr values, out Int64 card);

		/// <summary>
		///		CreateInstanceInContextStructure                        (https://rdf.bg/gkdoc/index.html?topic=CreateInstanceInContextStructure&lang=CS64)
		///
		///	InstanceInContext structures give you more detailed information about
		///	individual parts of the geometry of a certain instance visualized.
		///	It is allowed to have more then 1 InstanceInContext structures per instance.
		///	InstanceInContext structures are updated dynamically when the geometry
		///	structure is updated.
		/// </summary>
		[DllImport(libengine, EntryPoint = "CreateInstanceInContextStructure")]
		public static extern Int64 CreateInstanceInContextStructure(Int64 owlInstance);

		/// <summary>
		///		DestroyInstanceInContextStructure                       (https://rdf.bg/gkdoc/index.html?topic=DestroyInstanceInContextStructure&lang=CS64)
		///
		///	InstanceInContext structures are updated dynamically and therefore even while the cost
		///	in performance and memory is limited it is advised to destroy structures as soon
		///	as they are obsolete.
		/// </summary>
		[DllImport(libengine, EntryPoint = "DestroyInstanceInContextStructure")]
		public static extern void DestroyInstanceInContextStructure(Int64 owlInstanceInContext);

		/// <summary>
		///		InstanceInContextChild                                  (https://rdf.bg/gkdoc/index.html?topic=InstanceInContextChild&lang=CS64)
		///
		/// </summary>
		[DllImport(libengine, EntryPoint = "InstanceInContextChild")]
		public static extern Int64 InstanceInContextChild(Int64 owlInstanceInContext);

		/// <summary>
		///		InstanceInContextNext                                   (https://rdf.bg/gkdoc/index.html?topic=InstanceInContextNext&lang=CS64)
		///
		/// </summary>
		[DllImport(libengine, EntryPoint = "InstanceInContextNext")]
		public static extern Int64 InstanceInContextNext(Int64 owlInstanceInContext);

		/// <summary>
		///		InstanceInContextIsUpdated                              (https://rdf.bg/gkdoc/index.html?topic=InstanceInContextIsUpdated&lang=CS64)
		///
		/// </summary>
		[DllImport(libengine, EntryPoint = "InstanceInContextIsUpdated")]
		public static extern Int64 InstanceInContextIsUpdated(Int64 owlInstanceInContext);

		/// <summary>
		///		RemoveInstance                                          (https://rdf.bg/gkdoc/index.html?topic=RemoveInstance&lang=CS64)
		///
		///	This function removes an instance from the internal structure.
		///	In case copies are created by the host this function checks if all
		///	copies are removed otherwise the instance will stay available.
		///	Return value is 0 if everything went ok and positive in case of an error
		/// </summary>
		[DllImport(libengine, EntryPoint = "RemoveInstance")]
		public static extern Int64 RemoveInstance(Int64 owlInstance);

		/// <summary>
		///		RemoveInstanceRecursively                               (https://rdf.bg/gkdoc/index.html?topic=RemoveInstanceRecursively&lang=CS64)
		///
		///	This function removes an instance recursively from the internal structure.
		///	In case checkInverseRelations is non-zero only instances that are not referenced
		///	by other existing instances.
		///
		///	Return value is total number of removed instances
		/// </summary>
		[DllImport(libengine, EntryPoint = "RemoveInstanceRecursively")]
		public static extern Int64 RemoveInstanceRecursively(Int64 owlInstance);

		/// <summary>
		///		RemoveInstances                                         (https://rdf.bg/gkdoc/index.html?topic=RemoveInstances&lang=CS64)
		///
		///	This function removes all available instances for the given model 
		///	from the internal structure.
		///	Return value is the number of removed instances.
		/// </summary>
		[DllImport(libengine, EntryPoint = "RemoveInstances")]
		public static extern Int64 RemoveInstances(Int64 model);

		/// <summary>
		///		IsInstance                                              (https://rdf.bg/gkdoc/index.html?topic=IsInstance&lang=CS64)
		///
		///	Returns OwlInstance if the argument rdfsResource is an actual active instance in an active model. It returns 0 in all other cases,
		///	i.e. this could mean the model is already closed, the instance is inactive or removed or the session is closed.
		///	It could also mean it represents a handle to another resource, for example a class, property or model.
		/// </summary>
		[DllImport(libengine, EntryPoint = "IsInstance")]
		public static extern Int64 IsInstance(Int64 rdfsResource);

		/// <summary>
		///		IsKindOfClass                                           (https://rdf.bg/gkdoc/index.html?topic=IsKindOfClass&lang=CS64)
		///
		///	...
		/// </summary>
		public static bool IsKindOfClass(Int64 myOwlClass, Int64 owlClass)
		{
			if (myOwlClass == owlClass)
				return	true;
			Int64	parentOwlClass = GetClassParentsByIterator(myOwlClass, 0);
			while (parentOwlClass != 0)
			{
				if (IsKindOfClass(parentOwlClass, owlClass))
					return	true;
				parentOwlClass = GetClassParentsByIterator(myOwlClass, parentOwlClass);
			}
			return	false;
		}

		/// <summary>
		///		IsInstanceOfClass                                       (https://rdf.bg/gkdoc/index.html?topic=IsInstanceOfClass&lang=CS64)
		///
		///	...
		/// </summary>
		public static bool IsInstanceOfClass(Int64 owlInstance, string name)
		{
			return IsKindOfClass(GetInstanceClass(owlInstance), GetClassByName(GetModel(owlInstance), name));
		}

		public static bool IsInstanceOfClass(Int64 owlInstance, byte[] name)
		{
			return IsKindOfClass(GetInstanceClass(owlInstance), GetClassByName(GetModel(owlInstance), name));
		}

		/// <summary>
		///		IsInstanceOfClassExact                                  (https://rdf.bg/gkdoc/index.html?topic=IsInstanceOfClassExact&lang=CS64)
		///
		///	...
		/// </summary>
		public static bool IsInstanceOfClassExact(Int64 owlInstance, string name)
		{
			return GetInstanceClass(owlInstance) == GetClassByName(GetModel(owlInstance), name);
		}

		public static bool IsInstanceOfClassExact(Int64 owlInstance, byte[] name)
		{
			return GetInstanceClass(owlInstance) == GetClassByName(GetModel(owlInstance), name);
		}

		//
		//  Retrieve Geometry API Calls
		//

		/// <summary>
		///		CalculateInstance                                       (https://rdf.bg/gkdoc/index.html?topic=CalculateInstance&lang=CS64)
		///
		///	This function prepares the content to be ready so the buffers can be filled.
		///	It returns the minimum size the buffers should be. This is only the case
		///	when the pointer is given, all arguments are allowed to be nullptr.
		///
		///	Note: This function needs to be called directly before UpdateVertexBuffer(),
		///		  UpdateIndexBuffer() and UpdateTransformationBuffer().
		/// </summary>
		[DllImport(libengine, EntryPoint = "CalculateInstance")]
		public static extern Int64 CalculateInstance(Int64 owlInstance, out Int64 vertexBufferSize, out Int64 indexBufferSize, out Int64 transformationBufferSize);

		[DllImport(libengine, EntryPoint = "CalculateInstance")]
		public static extern Int64 CalculateInstance(Int64 owlInstance, out Int64 vertexBufferSize, out Int64 indexBufferSize, IntPtr transformationBufferSize);

		[DllImport(libengine, EntryPoint = "CalculateInstance")]
		public static extern Int64 CalculateInstance(Int64 owlInstance, out Int64 vertexBufferSize, IntPtr indexBufferSize, out Int64 transformationBufferSize);

		[DllImport(libengine, EntryPoint = "CalculateInstance")]
		public static extern Int64 CalculateInstance(Int64 owlInstance, out Int64 vertexBufferSize, IntPtr indexBufferSize, IntPtr transformationBufferSize);

		[DllImport(libengine, EntryPoint = "CalculateInstance")]
		public static extern Int64 CalculateInstance(Int64 owlInstance, IntPtr vertexBufferSize, out Int64 indexBufferSize, out Int64 transformationBufferSize);

		[DllImport(libengine, EntryPoint = "CalculateInstance")]
		public static extern Int64 CalculateInstance(Int64 owlInstance, IntPtr vertexBufferSize, out Int64 indexBufferSize, IntPtr transformationBufferSize);

		[DllImport(libengine, EntryPoint = "CalculateInstance")]
		public static extern Int64 CalculateInstance(Int64 owlInstance, IntPtr vertexBufferSize, IntPtr indexBufferSize, out Int64 transformationBufferSize);

		[DllImport(libengine, EntryPoint = "CalculateInstance")]
		public static extern Int64 CalculateInstance(Int64 owlInstance, IntPtr vertexBufferSize, IntPtr indexBufferSize, IntPtr transformationBufferSize);

		public static Int64 CalculateInstance(Int64 owlInstance, out Int64 vertexBufferSize, out Int64 indexBufferSize)
		{
			return CalculateInstance(owlInstance, out vertexBufferSize, out indexBufferSize, IntPtr.Zero);
		}

		/// <summary>
		///		UpdateInstance                                          (https://rdf.bg/gkdoc/index.html?topic=UpdateInstance&lang=CS64)
		///
		///	This function prepares the content to be ready without filling the buffers
		///	as done within CalculateInstance(). CalculateInstance calls this function as a start.
		///	This function will also set the derived values for the instance passed as argument.
		///	For example the coordinates values of a MultiplicationMatrix will be set if the array is
		///	defined.
		/// </summary>
		[DllImport(libengine, EntryPoint = "UpdateInstance")]
		public static extern Int64 UpdateInstance(Int64 owlInstance);

		/// <summary>
		///		IsUpToDate                                              (https://rdf.bg/gkdoc/index.html?topic=IsUpToDate&lang=CS64)
		///
		///	This function returns if an instance has geometry derived and if this
		///	geometry is still up-to-date. It could return false if geometry has never been updated
		///	or in case a property has been updated, or a (recursively) related instance has an updated property since
		///	last calculation of geometry.
		/// </summary>
		[DllImport(libengine, EntryPoint = "IsUpToDate")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool IsUpToDate(Int64 owlInstance);

		/// <summary>
		///		SetPropertyDerived                                      (https://rdf.bg/gkdoc/index.html?topic=SetPropertyDerived&lang=CS64)
		///
		///	This function sets if the property of an instance, class or model is derived.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetPropertyDerived")]
		public static extern void SetPropertyDerived(Int64 rdfsResource, Int64 rdfProperty, [param: MarshalAs(UnmanagedType.U1)] bool derived);

		/// <summary>
		///		GetPropertyDerived                                      (https://rdf.bg/gkdoc/index.html?topic=GetPropertyDerived&lang=CS64)
		///
		///	This function returns true if instance, class or model has the property set as derived.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetPropertyDerived")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool GetPropertyDerived(Int64 rdfsResource, Int64 rdfProperty);

		/// <summary>
		///		GetClassModificationMark                                (https://rdf.bg/gkdoc/index.html?topic=GetClassModificationMark&lang=CS64)
		///
		///	This function returns value that indicated class modification time but it is not the time.
		///	If a class or any of its parents have been modified the value will increase.
		///	If a class or any of its parents have been modified later then another the value will be bigger.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetClassModificationMark")]
		public static extern Int64 GetClassModificationMark(Int64 owlClass);

		/// <summary>
		///		UpdateClassModificationMark                             (https://rdf.bg/gkdoc/index.html?topic=UpdateClassModificationMark&lang=CS64)
		///
		///	This function informs class it has been changed externally.
		///	Application may want to call it when it changed its class external reference data. 
		/// </summary>
		[DllImport(libengine, EntryPoint = "UpdateClassModificationMark")]
		public static extern void UpdateClassModificationMark(Int64 owlClass);

		/// <summary>
		///		InferenceInstance                                       (https://rdf.bg/gkdoc/index.html?topic=InferenceInstance&lang=CS64)
		///
		///	This function fills in values that are implicitly known but not given by the user. This function
		///	can also be used to identify default values of properties if not given.
		/// </summary>
		[DllImport(libengine, EntryPoint = "InferenceInstance")]
		public static extern Int64 InferenceInstance(Int64 owlInstance);

		/// <summary>
		///		UpdateInstanceVertexBuffer                              (https://rdf.bg/gkdoc/index.html?topic=UpdateInstanceVertexBuffer&lang=CS64)
		///
		///	This function should be preceded by the function CalculateInstances(),
		///	the only allowed other API functions in between are UpdateIndexBuffer()
		///	and UpdateTransformationBuffer().
		///	It is expected to be called with a buffer vertexBuffer of at least the size as 
		///	given by CalculateInstances().
		///	If not called for the first time it will expect to contain the same content as
		///	from previous call, even is size is changed. This can be overruled by 
		///	the function ClearedExternalBuffers().
		/// </summary>
		[DllImport(libengine, EntryPoint = "UpdateInstanceVertexBuffer")]
		public static extern Int64 UpdateInstanceVertexBuffer(Int64 owlInstance, out float vertexBuffer);

		[DllImport(libengine, EntryPoint = "UpdateInstanceVertexBuffer")]
		public static extern Int64 UpdateInstanceVertexBuffer(Int64 owlInstance, float[] vertexBuffer);

		[DllImport(libengine, EntryPoint = "UpdateInstanceVertexBuffer")]
		public static extern Int64 UpdateInstanceVertexBuffer(Int64 owlInstance, out double vertexBuffer);

		[DllImport(libengine, EntryPoint = "UpdateInstanceVertexBuffer")]
		public static extern Int64 UpdateInstanceVertexBuffer(Int64 owlInstance, [Out] double[] vertexBuffer);

		/// <summary>
		///		UpdateInstanceVertexBufferTrimmed                       (https://rdf.bg/gkdoc/index.html?topic=UpdateInstanceVertexBufferTrimmed&lang=CS64)
		///
		///	This function is an alternative for UpdateInstanceVertexBuffer(),
		///	in case the vertex buffer should be divided over a set of arrays
		///	this function allows to fill part of the vertex buffer given a
		///	certain offset and size (both calculated in vertex element count).
		/// </summary>
		[DllImport(libengine, EntryPoint = "UpdateInstanceVertexBufferTrimmed")]
		public static extern Int64 UpdateInstanceVertexBufferTrimmed(Int64 owlInstance, out float vertexBuffer, Int64 offset, Int64 size);

		[DllImport(libengine, EntryPoint = "UpdateInstanceVertexBufferTrimmed")]
		public static extern Int64 UpdateInstanceVertexBufferTrimmed(Int64 owlInstance, float[] vertexBuffer, Int64 offset, Int64 size);

		[DllImport(libengine, EntryPoint = "UpdateInstanceVertexBufferTrimmed")]
		public static extern Int64 UpdateInstanceVertexBufferTrimmed(Int64 owlInstance, out double vertexBuffer, Int64 offset, Int64 size);

		[DllImport(libengine, EntryPoint = "UpdateInstanceVertexBufferTrimmed")]
		public static extern Int64 UpdateInstanceVertexBufferTrimmed(Int64 owlInstance, [Out] double[] vertexBuffer, Int64 offset, Int64 size);

		/// <summary>
		///		UpdateInstanceIndexBuffer                               (https://rdf.bg/gkdoc/index.html?topic=UpdateInstanceIndexBuffer&lang=CS64)
		///
		///	This function should be preceded by the function CalculateInstances(),
		///	the only allowed other API functions in between are UpdateVertexBuffer()
		///	and UpdateTransformationBuffer().
		///	It is expected to be called with a buffer indexBuffer of at least the size as 
		///	given by CalculateInstances().
		///	If not called for the first time it will expect to contain the same content as
		///	from previous call, even is size is changed. This can be overruled by 
		///	the function ClearedExternalBuffers().
		/// </summary>
		[DllImport(libengine, EntryPoint = "UpdateInstanceIndexBuffer")]
		public static extern Int64 UpdateInstanceIndexBuffer(Int64 owlInstance, out Int32 indexBuffer);

		[DllImport(libengine, EntryPoint = "UpdateInstanceIndexBuffer")]
		public static extern Int64 UpdateInstanceIndexBuffer(Int64 owlInstance, Int32[] indexBuffer);

		[DllImport(libengine, EntryPoint = "UpdateInstanceIndexBuffer")]
		public static extern Int64 UpdateInstanceIndexBuffer(Int64 owlInstance, out Int64 indexBuffer);

		[DllImport(libengine, EntryPoint = "UpdateInstanceIndexBuffer")]
		public static extern Int64 UpdateInstanceIndexBuffer(Int64 owlInstance, Int64[] indexBuffer);

		/// <summary>
		///		UpdateInstanceIndexBufferTrimmed                        (https://rdf.bg/gkdoc/index.html?topic=UpdateInstanceIndexBufferTrimmed&lang=CS64)
		///
		///	This function is an alternative for UpdateInstanceIndexBuffer(),
		///	in case the index buffer should be divided over a set of arrays
		///	this function allows to fill part of the index buffer given a
		///	certain offset and size.
		/// </summary>
		[DllImport(libengine, EntryPoint = "UpdateInstanceIndexBufferTrimmed")]
		public static extern Int64 UpdateInstanceIndexBufferTrimmed(Int64 owlInstance, out Int32 indexBuffer, Int64 offset, Int64 size);

		[DllImport(libengine, EntryPoint = "UpdateInstanceIndexBufferTrimmed")]
		public static extern Int64 UpdateInstanceIndexBufferTrimmed(Int64 owlInstance, Int32[] indexBuffer, Int64 offset, Int64 size);

		[DllImport(libengine, EntryPoint = "UpdateInstanceIndexBufferTrimmed")]
		public static extern Int64 UpdateInstanceIndexBufferTrimmed(Int64 owlInstance, out Int64 indexBuffer, Int64 offset, Int64 size);

		[DllImport(libengine, EntryPoint = "UpdateInstanceIndexBufferTrimmed")]
		public static extern Int64 UpdateInstanceIndexBufferTrimmed(Int64 owlInstance, Int64[] indexBuffer, Int64 offset, Int64 size);

		/// <summary>
		///		UpdateInstanceTransformationBuffer                      (https://rdf.bg/gkdoc/index.html?topic=UpdateInstanceTransformationBuffer&lang=CS64)
		///
		///	This function should be preceded by the function CalculateInstances(),
		///	the only allowed other API functions in between are UpdateVertexBuffer()
		///	and UpdateIndexBuffer().
		///	It is expected to be called with a buffer vertexBuffer of at least the size as 
		///	given by CalculateInstances().
		///	If not called for the first time it will expect to contain the same content as
		///	from previous call, even is size is changed. This can be overruled by 
		///	the function ClearedExternalBuffers().
		/// </summary>
		[DllImport(libengine, EntryPoint = "UpdateInstanceTransformationBuffer")]
		public static extern Int64 UpdateInstanceTransformationBuffer(Int64 owlInstance, out double transformationBuffer);

		[DllImport(libengine, EntryPoint = "UpdateInstanceTransformationBuffer")]
		public static extern Int64 UpdateInstanceTransformationBuffer(Int64 owlInstance, [Out] double[] transformationBuffer);

		/// <summary>
		///		ClearedInstanceExternalBuffers                          (https://rdf.bg/gkdoc/index.html?topic=ClearedInstanceExternalBuffers&lang=CS64)
		///
		///	This function tells the engine that all buffers have no memory of earlier filling 
		///	for a certain instance.
		///	This means that even when buffer content didn't changed it will be updated when
		///	functions UpdateVertexBuffer(), UpdateIndexBuffer() and/or transformationBuffer()
		///	are called for this specific instance.
		/// </summary>
		[DllImport(libengine, EntryPoint = "ClearedInstanceExternalBuffers")]
		public static extern void ClearedInstanceExternalBuffers(Int64 owlInstance);

		/// <summary>
		///		ClearedExternalBuffers                                  (https://rdf.bg/gkdoc/index.html?topic=ClearedExternalBuffers&lang=CS64)
		///
		///	This function tells the engine that all buffers have no memory of earlier filling.
		///	This means that even when buffer content didn't changed it will be updated when
		///	functions UpdateVertexBuffer(), UpdateIndexBuffer() and/or transformationBuffer()
		///	are called.
		/// </summary>
		[DllImport(libengine, EntryPoint = "ClearedExternalBuffers")]
		public static extern void ClearedExternalBuffers(Int64 model);

		/// <summary>
		///		GetConceptualFaceCnt                                    (https://rdf.bg/gkdoc/index.html?topic=GetConceptualFaceCnt&lang=CS64)
		///
		///	This function returns the number of conceptual faces for a certain instance.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetConceptualFaceCnt")]
		public static extern Int64 GetConceptualFaceCnt(Int64 owlInstance);

		/// <summary>
		///		GetConceptualFaceDiscriminator                          (https://rdf.bg/gkdoc/index.html?topic=GetConceptualFaceDiscriminator&lang=CS64)
		///
		///	This function returns a unique name for the conceptualFace.
		///	The name will be the same for each recalculation of the geometry.
		///	The return value (and optional argument name) have a valid content till the next call of this
		///	function or till the model is closed.
		///
		///	Note: This allows to keep track of conceptual faces if te number of conceptual faces changes.
		///	For example in case of a boolean operation where the type of placement of objects is changing. 
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetConceptualFaceDiscriminator")]
		public static extern IntPtr GetConceptualFaceDiscriminator(Int64 owlInstance, Int64 index, out IntPtr name);

		/// <summary>
		///		GetConceptualFaceDiscriminatorW                         (https://rdf.bg/gkdoc/index.html?topic=GetConceptualFaceDiscriminatorW&lang=CS64)
		///
		///	This function returns a unique name for the conceptualFace.
		///	The name will be the same for each recalculation of the geometry.
		///	The return value (and optional argument name) have a valid content till the next call of this
		///	function or till the model is closed.
		///
		///	Note: This allows to keep track of conceptual faces if te number of conceptual faces changes.
		///	For example in case of a boolean operation where the type of placement of objects is changing. 
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetConceptualFaceDiscriminatorW")]
		public static extern IntPtr GetConceptualFaceDiscriminatorW(Int64 owlInstance, Int64 index, out IntPtr name);

		/// <summary>
		///		GetConceptualFace                                       (https://rdf.bg/gkdoc/index.html?topic=GetConceptualFace&lang=CS64)
		///
		///	This function returns a handle to the conceptual face. Be aware that different
		///	instances can return the same handles (however with possible different startIndices and noIndicesTriangles).
		///	Argument index should be at least zero and smaller then return value of GetConceptualFaceCnt().
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFace")]
		public static extern Int64 GetConceptualFace(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		public static Int64 GetConceptualFace(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints)
		{
			return GetConceptualFace(owlInstance, index, out startIndexTriangles, out noIndicesTriangles, out startIndexLines, out noIndicesLines, out startIndexPoints, out noIndicesPoints, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
		}

		public static Int64 GetConceptualFace(Int64 owlInstance, Int64 index)
		{
			return GetConceptualFace(owlInstance, index, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
		}

		/// <summary>
		///		GetConceptualFaceMatrix                                 (https://rdf.bg/gkdoc/index.html?topic=GetConceptualFaceMatrix&lang=CS64)
		///
		///	This function returns the transformation matrix of the conceptual face.
		///
		///	The matrix is defined as a 12 element matrix.
		///
		///	In case matrix is not allocated by the host the matrix is outdated the moment the same call is called again.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetConceptualFaceMatrix")]
		public static extern double[]? GetConceptualFaceMatrix(Int64 owlInstance, Int64 index, out double matrix);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceMatrix")]
		public static extern double[]? GetConceptualFaceMatrix(Int64 owlInstance, Int64 index, [Out] double[] matrix);

		/// <summary>
		///		GetConceptualFaceMaterial                               (https://rdf.bg/gkdoc/index.html?topic=GetConceptualFaceMaterial&lang=CS64)
		///
		///	This function returns the material instance relevant for this
		///	conceptual face.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetConceptualFaceMaterial")]
		public static extern Int64 GetConceptualFaceMaterial(Int64 conceptualFace);

		/// <summary>
		///		GetConceptualFaceOriginCnt                              (https://rdf.bg/gkdoc/index.html?topic=GetConceptualFaceOriginCnt&lang=CS64)
		///
		///	This function returns the number of instances that are the source primitive/concept
		///	for this conceptual face.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetConceptualFaceOriginCnt")]
		public static extern Int64 GetConceptualFaceOriginCnt(Int64 conceptualFace);

		/// <summary>
		///		GetConceptualFaceOrigin                                 (https://rdf.bg/gkdoc/index.html?topic=GetConceptualFaceOrigin&lang=CS64)
		///
		///	This function returns a handle to the instance that is the source primitive/concept
		///	for this conceptual face.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetConceptualFaceOrigin")]
		public static extern Int64 GetConceptualFaceOrigin(Int64 conceptualFace, Int64 index);

		/// <summary>
		///		GetConceptualFaceOriginEx                               (https://rdf.bg/gkdoc/index.html?topic=GetConceptualFaceOriginEx&lang=CS64)
		///
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetConceptualFaceOriginEx")]
		public static extern void GetConceptualFaceOriginEx(Int64 conceptualFace, Int64 index, out Int64 originatingOwlInstance, out Int64 originatingConceptualFace);

		/// <summary>
		///		GetConceptualFaceXYZ2UV                                 (https://rdf.bg/gkdoc/index.html?topic=GetConceptualFaceXYZ2UV&lang=CS64)
		///
		///	This function returns UV coordinates for a specific conceptualFace given its real world coordinates.
		///	The UV coordinates are expected to be both (inclusive) between 0. and 1., i.e. [0..1].
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetConceptualFaceXYZ2UV")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool GetConceptualFaceXYZ2UV(Int64 owlInstance, Int64 index, out double u, out double v, double x, double y, double z);

		/// <summary>
		///		GetConceptualFaceUV2XYZ                                 (https://rdf.bg/gkdoc/index.html?topic=GetConceptualFaceUV2XYZ&lang=CS64)
		///
		///	This function returns real world coordinates for a specific conceptualFace given its UV coordinates.
		///	The UV coordinates are expected to be both (inclusive) between 0. and 1., i.e. [0..1].
		///
		///	Note: the returned value is the exact location within the 3D model space
		///	    according to the internal definition. This can slightly differ from the
		///	    generated geometry because of segmentation.
		///
		///	Therefore the following code returns the same values for u and v (if proper values, i.e. both within range [0..1]):
		///	    double  u = .., v = ..;
		///	    double  x, y, z;
		///	    GetConceptualFaceUV2XYZ(conceptualFace, &x, &y, &z, u, v);
		///	    GetConceptualFaceUV2XYZ(conceptualFace, &u, &v, x, y, z);
		///
		///	The following code returns potentially not exactly the same values for x, y, z (if values are from resutling geometry):
		///	    double  x = .., y = .., z = ..;
		///	    double  u, v;
		///	    GetConceptualFaceUV2XYZ(conceptualFace, &u, &v, x, y, z);
		///	    GetConceptualFaceUV2XYZ(conceptualFace, &x, &y, &z, u, v);
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetConceptualFaceUV2XYZ")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool GetConceptualFaceUV2XYZ(Int64 owlInstance, Int64 index, out double x, out double y, out double z, out double Nx, out double Ny, out double Nz, double u, double v);

		/// <summary>
		///		GetFaceCnt                                              (https://rdf.bg/gkdoc/index.html?topic=GetFaceCnt&lang=CS64)
		///
		///	This function returns the number of faces for a certain instance.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetFaceCnt")]
		public static extern Int64 GetFaceCnt(Int64 owlInstance);

		/// <summary>
		///		GetFace                                                 (https://rdf.bg/gkdoc/index.html?topic=GetFace&lang=CS64)
		///
		///	This function gets the individual faces including the meta data, i.e. the number of openings within this specific face.
		///	This call is for very dedicated use, it would be more common to iterate over the individual conceptual faces.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetFace")]
		public static extern void GetFace(Int64 owlInstance, Int64 index, out Int64 startIndex, out Int64 noOpenings);

		/// <summary>
		///		GetDependingPropertyCnt                                 (https://rdf.bg/gkdoc/index.html?topic=GetDependingPropertyCnt&lang=CS64)
		///
		///	This function returns the number of properties that are of influence on the
		///	location and form of the conceptualFace.
		///
		///	Note: BE AWARE, THIS FUNCTION EXPECTS A TREE, NOT A NETWORK, IN CASE OF A NETWORK THIS FUNCTION CAN LOCK THE ENGINE
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetDependingPropertyCnt")]
		public static extern Int64 GetDependingPropertyCnt(Int64 baseOwlInstance, Int64 conceptualFace);

		/// <summary>
		///		GetDependingProperty                                    (https://rdf.bg/gkdoc/index.html?topic=GetDependingProperty&lang=CS64)
		///
		///	This function returns a handle to the property that is the 'index'-th property
		///	of influence on the form. It also returns the handle to instance this property
		///	belongs to.
		///
		///	Note: the returned property is always a property
		///	Note: if input is incorrect (for example index is in wrong domain) _property and
		///		  instance will be both zero.
		///	Note: BE AWARE, THIS FUNCTION EXPECTS A TREE, NOT A NETWORK, IN CASE OF A NETWORK THIS FUNCTION CAN LOCK THE ENGINE
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetDependingProperty")]
		public static extern void GetDependingProperty(Int64 baseOwlInstance, Int64 conceptualFace, Int64 index, out Int64 owlInstance, out Int64 owlDatatypeProperty);

		/// <summary>
		///		SetFormat                                               (https://rdf.bg/gkdoc/index.html?topic=SetFormat&lang=CS64)
		///
		///	This function sets the type of export format, by setting a mask
		///		bit 0 & 1:
		///			00	Each vertex is unique (although mostly irrelevant UpdateIndexBuffer() and 
		///				UpdateTransformationBuffer() are still returning information)
		///			01	Each index is unique => vertices are not necessarily (although mostly
		///				irrelevant UpdateTransformationBuffer() is still returning information)
		///			10	Single level Transformations are used, most optimal when using DirectX till version 11
		///				and OpenGL till version 2
		///			11	Nested Transformations are used, most optimal but till 2011 no known support of
		///				low level 3D interfaces like DirectX and OpenGL
		///		bit 2:	(FORMAT_SIZE_VERTEX_DOUBLE)
		///			0	Vertex items returned as float (4 byte/32 bit)
		///			1	Vertex items returned as double (8 byte/64 bit)
		///		bit 3:	(FORMAT_SIZE_INDEX_INT64)
		///			0	Index items returned as int32_t (4 byte/32 bit)
		///			1	Index items returned as int64_t (8 byte/64 bit) (only available in 64 bit mode)
		///
		///		bit 4:	(FORMAT_VERTEX_POINT)
		///			0	Vertex does not contain 3D point info
		///			1	Vertex does contain 3D point info
		///		bit 5:	(FORMAT_VERTEX_NORMAL)
		///			0	Vertex does not contain 3D normal vector info
		///			1	Vertex does contain 3D normal vector info => if set, bit 4 will also be set
		///		bit 6:	(FORMAT_VERTEX_TEXTURE_UV)
		///			0	Vertex does not contain first 2D texture info
		///			1	Vertex does contain first 2D texture info
		///		bit 7:	(FORMAT_VERTEX_TEXTURE2_UV)
		///			0	Vertex does not contain second 2D texture info
		///			1	Vertex does contain second 2D texture info => if set, bit 6 will also be set
		///
		///		bit 8:	(FORMAT_EXPORT_TRIANGLES)
		///			0	No object form triangles are exported
		///			1	Object form triangles are exported (effective if instance contains faces and/or solids)
		///		bit 9:	(FORMAT_EXPORT_LINES)
		///			0	No object polygon lines are exported
		///			1	Object polygon lines are exported (effective if instance contains line representations)
		///		bit 10:	(FORMAT_EXPORT_POINTS)
		///			0	No object points are exported
		///			1	Object points are exported (effective if instance contains point representations)
		///
		///		bit 11:	Reserved, by default 0
		///
		///		bit 12:	(FORMAT_EXPORT_FACE_POLYGONS)
		///			0	No object face polygon lines are exported
		///			1	Object face polygon lines (dense wireframe) are exported => if set, bit 8 will also be set
		///		bit 13:	(FORMAT_EXPORT_CONCEPTUAL_FACE_POLYGONS)
		///			0	No object conceptual face polygon lines are exported
		///			1	Object conceptual face polygon lines (wireframe) are exported => if set, bit 12 will also be set
		///		bit 14:	(FORMAT_EXPORT_POLYGONS_AS_TUPLES)
		///			0	Polygon lines (wireframe) exported as list, i.e. typical 4 point polygon exported as  0 1 2 3 0 -1
		///			1	Polygon lines (wireframe) exported as tuples, i.e. typical 4 point polygon exported as 0 1 1 2 2 3 3 0
		///
		///		bit 15:	(FORMAT_EXPORT_ADVANCED_NORMALS)
		///			0	All normal vectors of triangles are transformed orthogonal to the 2D face they belong to
		///			1	Normal vectors are exported to be in line with the original semantic form description (could be non orthogonal to the 2D face) 
		///
		///		bit 16:	(FORMAT_EXPORT_DIRECTX)
		///			0	no specific behavior
		///			1	Where possible DirectX compatibility is given to exported data (i.e. order of components in vertex buffer)
		///					 => [bit 20, bit 21 both UNSET]
		///					 => if set, bit 17 will be unset
		///
		///		bit 17:	(FORMAT_EXPORT_OPENGL)
		///			0	no specific behavior
		///			1	Where possible OpenGL compatibility is given to exported data (i.e. order of components in vertex buffer and inverted texture coordinates in Y direction)
		///					 => [bit 20, bit 21 both SET]
		///					 => if set, bit 16 will be unset
		///
		///		bit 18:	(FORMAT_EXPORT_DOUBLE_SIDED)
		///			0	All faces are defined as calculated
		///			1	Every face has exactly one opposite face (normally both index and vertex buffer are doubled in size)
		///
		///		bit 19:	Reserved, by default 0
		///
		///		bit 20-23:
		///			0000	version 0 (used in case there is different behavior between versions in DirectX or OpenGL)
		///			....	...
		///			1111	version 15
		///
		///		bit 20:	(FORMAT_EXPORT_VERSION_0001)
		///			0	Standard Triangle Rotation (LHS as expected by DirectX) 
		///			1	Opposite Triangle Rotation (RHS as expected by OpenGL)
		///		bit 21:	(FORMAT_EXPORT_VERSION_0010)
		///			0	X, Y, Z (nX, nY, nZ) formatted as <X Y Z> considering internal concepts
		///			1	X, Y, Z (nX, nY, nZ) formatted as <X -Z Y>, i.e. X, -Z, Y (nX, -nZ, nY) considering internal concepts (OpenGL)
		///
		///		bit 24:	(FORMAT_VERTEX_COLOR_AMBIENT)
		///			0	Vertex does not contain Ambient color information
		///			1	Vertex does contain Ambient color information
		///		bit 25:	(FORMAT_VERTEX_COLOR_DIFFUSE)
		///			0	Vertex does not contain Diffuse color information
		///			1	Vertex does contain Diffuse color information
		///		bit 26:	(FORMAT_VERTEX_COLOR_EMISSIVE)
		///			0	Vertex does not contain Emissive color information
		///			1	Vertex does contain Emissive color information
		///		bit 27:	(FORMAT_VERTEX_COLOR_SPECULAR)
		///			0	Vertex does not contain Specular color information
		///			1	Vertex does contain Specular color information
		///
		///		bit 28:	(FORMAT_VERTEX_TEXTURE_TANGENT)
		///			0	Vertex does not contain tangent vector for first texture
		///			1	Vertex does contain tangent vector for first texture => if set, bit 6 will also be set
		///		bit 29:	(FORMAT_VERTEX_TEXTURE_BINORMAL)
		///			0	Vertex does not contain binormal vector for first texture
		///			1	Vertex does contain binormal vector for first texture => if set, bit 6 will also be set
		///		bit 30:	(FORMAT_VERTEX_TEXTURE2_TANGENT)		ONLY WORKS IN 64 BIT MODE
		///			0	Vertex does not contain tangent vector for second texture
		///			1	Vertex does contain tangent vector for second texture => if set, bit 6 will also be set
		///		bit 31:	(FORMAT_VERTEX_TEXTURE2_BINORMAL)		ONLY WORKS IN 64 BIT MODE
		///			0	Vertex does not contain binormal vector for second texture
		///			1	Vertex does contain binormal vector for second texture => if set, bit 6 will also be set
		///
		///		bit 26-31:	Reserved, by default 0
		///
		///		bit 32-63:	Reserved, by default 0
		///
		///	Note: default setting is 0000 0000 0000 0000   0000 0000 0000 0000  -  0000 0000 0000 0000   1000 0001  0011 0000 = h0000 0000 - 0000 8130 = 33072
		///
		///
		///	Depending on FORMAT_SIZE_VERTEX_DOUBLE each element in the vertex buffer is a double or float number.
		///	Number of elements for each vertex depends on format setting. You can get the number by GetVertexElementsCounts. 
		///	Each vertex block contains data items in an order according to the table below. The table also specifies when an item is present and number of elements 
		///	it occupied. Use GetVertexDataOffset or GetVertexColor to get required item. 
		///
		///	#	Vertex data item	Included when format setting bit is on					Size (num of elements)
		///	Point coordinates		X, Y, X				FORMAT_VERTEX_POINT	(bit 4)					3
		///	Normal coordinates		Nx, Ny, Nz			FORMAT_VERTEX_NORMAL (bit 5)				3
		///	Texture coordinates		T1u, T1v			FORMAT_VERTEX_TEXTURE_UV (bit 6)			2
		///	2nd Texture coordinates	T2u, T2v			FORMAT_VERTEX_TEXTURE2_UV (bit 7)			2
		///	Ambient color								FORMAT_VERTEX_COLOR_AMBIENT (bit 24)		1
		///	Diffuse color								FORMAT_VERTEX_COLOR_DIFFUSE (bit 25)		1
		///	Emissive color								FORMAT_VERTEX_COLOR _EMISSIVE (bit 26)		1
		///	Specular color								FORMAT_VERTEX_COLOR _SPECULAR (bit 27)		1
		///	Texture tangent			T1Tx, T1Ty, T1Tz	FORMAT_VERTEX_TEXTURE_TANGENT (bit 28)		3
		///	Texture binormal		T1BNx,T1BNy,T1BNz	FORMAT_VERTEX_TEXTURE_BINORMAL (bit 29)		3
		///	2nd texture tangent		T2Tx, T2Ty, T2Tz	FORMAT_VERTEX_TEXTURE2_TANGENT (bit 30)		3
		///	2nd texture binormal	T2BNx,T2BNy,T2BNz	FORMAT_VERTEX_TEXTURE2_BINORMAL (bit 31)	3
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetFormat")]
		public static extern UInt64 SetFormat(Int64 model, UInt64 setting, UInt64 mask);

		public static UInt64 SetFormat(Int64 model)
		{
			return SetFormat(model, 0, 0);
		}

		/// <summary>
		///		GetFormat                                               (https://rdf.bg/gkdoc/index.html?topic=GetFormat&lang=CS64)
		///
		///	Returns the current format given a mask.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetFormat")]
		public static extern UInt64 GetFormat(Int64 model, UInt64 mask);

		public static UInt64 GetFormat(Int64 model)
		{
			return GetFormat(model, 0);
		}

		/// <summary>
		///		GetVertexDataOffset                                     (https://rdf.bg/gkdoc/index.html?topic=GetVertexDataOffset&lang=CS64)
		///
		///	Returns offset of the required data in a vertex elements array with the specified format settings
		///	requiredData is one of the control vertex data bits (FORMAT_VERTEX...) or 0 to get count of all elements in vertex buffer
		///	Functions returns -1 if the required data are absent with the settings.
		///
		///	Ensure your settings are actual. They may be differ you pass to SetFormat (for example because of mask)
		///	It's preferable to inquire resulting setting with GetFormat(model, GetFormat(0, 0))
		///
		///	Note: vertex buffer element is a double or a float number depending on FORMAT_SIZE_VERTEX_DOUBLE flag. 
		///	If you need offset in bytes multiply by size of element.
		///	Compare to SetFormat that returns size of vertex data in bytes.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetVertexDataOffset")]
		public static extern Int32 GetVertexDataOffset(Int64 requiredData, Int64 setting);

		/// <summary>
		///		SetBehavior                                             (https://rdf.bg/gkdoc/index.html?topic=SetBehavior&lang=CS64)
		///
		///	This function sets the type of behavior, by setting a mask
		///
		///		bit 0-7:	Reserved, by default 0
		///
		///		bit 8:
		///			0	Do not optimize
		///			1	Vertex items returned as double (8 byte/64 bit)
		///
		///		bit 9-31:	Reserved, by default 0
		///
		///		bit 32-63:	Reserved, by default 0
		///
		///	Note: default setting is 0000 0000 0000 0000   0000 0000 0000 0000  -  0000 0000 0000 0000   0000 0001  0000 0000 = h0000 0000 - 0000 0100 = 256
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetBehavior")]
		public static extern void SetBehavior(Int64 model, UInt64 setting, UInt64 mask);

		/// <summary>
		///		GetBehavior                                             (https://rdf.bg/gkdoc/index.html?topic=GetBehavior&lang=CS64)
		///
		///	Returns the current behavior given a mask.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetBehavior")]
		public static extern UInt64 GetBehavior(Int64 model, UInt64 mask);

		/// <summary>
		///		SetVertexBufferTransformation                           (https://rdf.bg/gkdoc/index.html?topic=SetVertexBufferTransformation&lang=CS64)
		///
		///	Sets the transformation for a Vertex Buffer.
		///	The transformation will always be calculated in 64 bit, even if the vertex element size is 32 bit.
		///	This function can be called just before updating the vertex buffer.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetVertexBufferTransformation")]
		public static extern void SetVertexBufferTransformation(Int64 model, ref double matrix);

		[DllImport(libengine, EntryPoint = "SetVertexBufferTransformation")]
		public static extern void SetVertexBufferTransformation(Int64 model, double[] matrix);

		/// <summary>
		///		GetVertexBufferTransformation                           (https://rdf.bg/gkdoc/index.html?topic=GetVertexBufferTransformation&lang=CS64)
		///
		///	Gets the transformation for a Vertex Buffer.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetVertexBufferTransformation")]
		public static extern void GetVertexBufferTransformation(Int64 model, out double matrix);

		[DllImport(libengine, EntryPoint = "GetVertexBufferTransformation")]
		public static extern void GetVertexBufferTransformation(Int64 model, [Out] double[] matrix);

		/// <summary>
		///		SetIndexBufferOffset                                    (https://rdf.bg/gkdoc/index.html?topic=SetIndexBufferOffset&lang=CS64)
		///
		///	Sets the offset for an Index Buffer.
		///	It is important call this function before updating the vertex buffer. 
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetIndexBufferOffset")]
		public static extern void SetIndexBufferOffset(Int64 model, Int64 offset);

		/// <summary>
		///		GetIndexBufferOffset                                    (https://rdf.bg/gkdoc/index.html?topic=GetIndexBufferOffset&lang=CS64)
		///
		///	Gets the current offset for an Index Buffer.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetIndexBufferOffset")]
		public static extern Int64 GetIndexBufferOffset(Int64 model);

		/// <summary>
		///		SetVertexBufferOffset                                   (https://rdf.bg/gkdoc/index.html?topic=SetVertexBufferOffset&lang=CS64)
		///
		///	Sets the offset for a Vertex Buffer.
		///	The offset will always be calculated in 64 bit, even if the vertex element size is 32 bit.
		///	This function can be called just before updating the vertex buffer.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetVertexBufferOffset")]
		public static extern void SetVertexBufferOffset(Int64 model, double x, double y, double z);

		public static void SetVertexBufferOffset(Int64 model, ref double[] offset)
		{
			if (offset != null)
			{
				SetVertexBufferOffset(
						model,
						offset[0],
						offset[1],
						offset[2]
					);
			}
			else
			{
				SetVertexBufferOffset(
						model,
						0.0,
						0.0,
						0.0
					);
			}
		}

		/// <summary>
		///		GetVertexBufferOffset                                   (https://rdf.bg/gkdoc/index.html?topic=GetVertexBufferOffset&lang=CS64)
		///
		///	Gets the offset for a Vertex Buffer.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetVertexBufferOffset")]
		public static extern void GetVertexBufferOffset(Int64 model, out double x, out double y, out double z);

		public static void GetVertexBufferOffset(Int64 model, ref double[] offset)
		{
			GetVertexBufferOffset(
					model,
					out offset[0],
					out offset[1],
					out offset[2]
				);
		}

		/// <summary>
		///		SetDefaultColor                                         (https://rdf.bg/gkdoc/index.html?topic=SetDefaultColor&lang=CS64)
		///
		///	Set the default values for the colors defined as argument.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetDefaultColor")]
		public static extern void SetDefaultColor(Int64 model, UInt32 ambient, UInt32 diffuse, UInt32 emissive, UInt32 specular);

		/// <summary>
		///		GetDefaultColor                                         (https://rdf.bg/gkdoc/index.html?topic=GetDefaultColor&lang=CS64)
		///
		///	Retrieve the default values for the colors defined as argument.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetDefaultColor")]
		public static extern void GetDefaultColor(Int64 model, out UInt32 ambient, out UInt32 diffuse, out UInt32 emissive, out UInt32 specular);

		/// <summary>
		///		CheckConsistency                                        (https://rdf.bg/gkdoc/index.html?topic=CheckConsistency&lang=CS64)
		///
		///	This function returns information about the consistency of each instance.
		///
		///	The mask defined what type of information can be retrieved from this call, the mask is a bitwise definition.
		///
		///		bit 0:	Check Design Tree Consistency
		///		bit 1:	Check Consistency for Triangle Output (through API)
		///		bit 2:	Check Consistency for Line Output (through API)
		///		bit 3:	Check Consistency for Point Output (through API)
		///		bit 4:	Check Consistency for Generated Surfaces (through API)
		///		bit 5:	Check Consistency for Generated Surfaces (internal)
		///		bit 6:	Check Consistency for Generated Solids (through API)
		///		bit 7:	Check Consistency for Generated Solids (internal)
		///		bit 8:	Check Consistency for BoundingBox's
		///		bit 9:	Check Consistency for Triangulation
		///		bit 10: Check Consistency for Relations (through API)
		///
		///		bit 16:	Contains (Closed) Solid(s)
		///		bit 18:	Contains (Closed) Infinite Solid(s)
		///		bit 20:	Contains Closed Surface(s)
		///		bit 21:	Contains Open Surface(s)
		///		bit 22:	Contains Closed Infinite Surface(s)
		///		bit 23:	Contains Open Infinite Surface(s)
		///		bit 24:	Contains Closed Line(s)
		///		bit 25:	Contains Open Line(s)
		///		bit 26:	Contains Closed Infinite Line(s) [i.e. both ends in infinity]
		///		bit 27:	Contains Open Infinite Line(s) [i.e. one end in infinity]
		///		bit 28:	Contains (Closed) Point(s)
		///
		///	If a bit in the mask is set and the result of the check has an issue, the resulting value will have this bit set.
		///	i.e. any non-zero return value in Check Consistency is an indication that something is wrong or unexpected; 
		///	any non-zero return value in Contains is an indication that this type of geometry is expected in one of the instances; 
		/// </summary>
		[DllImport(libengine, EntryPoint = "CheckConsistency")]
		public static extern UInt64 CheckConsistency(Int64 model, UInt64 mask);

		/// <summary>
		///		CheckInstanceConsistency                                (https://rdf.bg/gkdoc/index.html?topic=CheckInstanceConsistency&lang=CS64)
		///
		///	This function returns information about the consistency of the instance and indirectly referenced instances.
		///
		///	The mask defined what type of information can be retrieved from this call, the mask is a bitwise definition.
		///
		///		bit 0:	Check Design Tree Consistency
		///		bit 1:	Check Consistency for Triangle Output (through API)
		///		bit 2:	Check Consistency for Line Output (through API)
		///		bit 3:	Check Consistency for Point Output (through API)
		///		bit 4:	Check Consistency for Generated Surfaces (through API)
		///		bit 5:	Check Consistency for Generated Surfaces (internal)
		///		bit 6:	Check Consistency for Generated Solids (through API)
		///		bit 7:	Check Consistency for Generated Solids (internal)
		///		bit 8:	Check Consistency for BoundingBox's
		///		bit 9:	Check Consistency for Triangulation
		///		bit 10: Check Consistency for Relations (through API)
		///
		///		bit 16:	Contains (Closed) Solid(s)
		///		bit 18:	Contains (Closed) Infinite Solid(s)
		///		bit 20:	Contains Closed Surface(s)
		///		bit 21:	Contains Open Surface(s)
		///		bit 22:	Contains Closed Infinite Surface(s)
		///		bit 23:	Contains Open Infinite Surface(s)
		///		bit 24:	Contains Closed Line(s)
		///		bit 25:	Contains Open Line(s)
		///		bit 26:	Contains Closed Infinite Line(s) [i.e. both ends in infinity]
		///		bit 27:	Contains Open Infinite Line(s) [i.e. one end in infinity]
		///		bit 28:	Contains (Closed) Point(s)
		///
		///	If a bit in the mask is set and the result of the check has an issue, the resulting value will have this bit set.
		///	i.e. any non-zero return value in Check Consistency is an indication that something is wrong or unexpected regarding the given instance; 
		///	any non-zero return value in Contains is an indication that this type of geometry is expected regarding the given instance; 
		/// </summary>
		[DllImport(libengine, EntryPoint = "CheckInstanceConsistency")]
		public static extern UInt64 CheckInstanceConsistency(Int64 owlInstance, UInt64 mask);

		/// <summary>
		///		IsDuplicate                                             (https://rdf.bg/gkdoc/index.html?topic=IsDuplicate&lang=CS64)
		///
		///	Checks if two geometry representations are (almost) similar except for a transformation matrix and a given epsilon.
		///	The parameter duplicateMatrix is optional and can be left to zero.
		/// </summary>
		[DllImport(libengine, EntryPoint = "IsDuplicate")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool IsDuplicate(Int64 originalOwlInstance, Int64 duplicateOwlInstance, out double duplicateMatrix, double absoluteEpsilon, double relativeEpsilon, [param: MarshalAs(UnmanagedType.U1)] bool checkMaterial);

		[DllImport(libengine, EntryPoint = "IsDuplicate")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool IsDuplicate(Int64 originalOwlInstance, Int64 duplicateOwlInstance, [Out] double[] duplicateMatrix, double absoluteEpsilon, double relativeEpsilon, [param: MarshalAs(UnmanagedType.U1)] bool checkMaterial);

		//
		//  Derived Geometry API Calls
		//

		/// <summary>
		///		GetPerimeter                                            (https://rdf.bg/gkdoc/index.html?topic=GetPerimeter&lang=CS64)
		///
		///	This function calculates the perimeter of an instance.
		///
		///	Note: internally the call does not store its results, any optimization based on known
		///		  dependencies between instances need to be implemented on the client.
		///	Note: due to internal structure using already calculated vertex buffer/index buffer does not
		///		  give any performance benefits, in opposite to GetVolume and GetArea
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetPerimeter")]
		public static extern double GetPerimeter(Int64 owlInstance);

		/// <summary>
		///		GetArea                                                 (https://rdf.bg/gkdoc/index.html?topic=GetArea&lang=CS64)
		///
		///	This function calculates the area of an instance.
		///	For performance reasons it is beneficial to call it with vertex and index buffer when
		///	the arrays are calculated anyway or Volume and Area are needed.
		///
		///	There are two ways to call GetVolume:
		///		vertexBuffer and indexBuffer are both zero: in this case the instance will be
		///				recalculated when needed. It is expected the client does not
		///				need the arrays itself or there is no performance issue.
		///		vertexBuffer and indexBuffer are both given: the call is placed directly after
		///				updateBuffer calls and no structural change to depending instances have 
		///				been done in between. The transformationMatrix array is not needed,
		///				even if it is being used due to not giving any performance gain to this
		///				operation.
		///
		///	Note: internally the call does not store its results, any optimization based on known
		///		  dependencies between instances need to be implemented on the client.
		///	Note: in case precision is important and vertex buffer is 32 bit it is advised to
		///		  set vertexBuffer and indexBuffer to 0 even if arrays are existing.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetArea")]
		public static extern double GetArea(Int64 owlInstance, ref float vertexBuffer, ref Int32 indexBuffer);

		[DllImport(libengine, EntryPoint = "GetArea")]
		public static extern double GetArea(Int64 owlInstance, ref float vertexBuffer, ref Int64 indexBuffer);

		[DllImport(libengine, EntryPoint = "GetArea")]
		public static extern double GetArea(Int64 owlInstance, ref double vertexBuffer, ref Int32 indexBuffer);

		[DllImport(libengine, EntryPoint = "GetArea")]
		public static extern double GetArea(Int64 owlInstance, ref double vertexBuffer, ref Int64 indexBuffer);

		[DllImport(libengine, EntryPoint = "GetArea")]
		public static extern double GetArea(Int64 owlInstance, IntPtr vertexBuffer, IntPtr indexBuffer);

		public static double GetArea(Int64 owlInstance)
		{
			return GetArea(owlInstance, IntPtr.Zero, IntPtr.Zero);
		}

		/// <summary>
		///		GetVolume                                               (https://rdf.bg/gkdoc/index.html?topic=GetVolume&lang=CS64)
		///
		///	This function calculates the volume of an instance.
		///	For performance reasons it is beneficial to call it with vertex and index buffer when
		///	the arrays are calculated anyway or Volume and Area are needed.
		///
		///	There are two ways to call GetVolume:
		///		vertexBuffer and indexBuffer are both zero: in this case the instance will be
		///				recalculated when needed. It is expected the client does not
		///				need the arrays itself or there is no performance issue.
		///		vertexBuffer and indexBuffer are both given: the call is placed directly after
		///				updateBuffer calls and no structural change to depending instances have 
		///				been done in between. The transformationMatrix array is not needed,
		///				even if it is being used due to not giving any performance gain to this
		///				operation.
		///
		///	Note: internally the call does not store its results, any optimization based on known
		///		  dependencies between instances need to be implemented on the client.
		///	Note: in case precision is important and vertex buffer is 32 bit it is advised to
		///		  set vertexBuffer and indexBuffer to 0 even if arrays are existing.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetVolume")]
		public static extern double GetVolume(Int64 owlInstance, ref float vertexBuffer, ref Int32 indexBuffer);

		[DllImport(libengine, EntryPoint = "GetVolume")]
		public static extern double GetVolume(Int64 owlInstance, ref float vertexBuffer, ref Int64 indexBuffer);

		[DllImport(libengine, EntryPoint = "GetVolume")]
		public static extern double GetVolume(Int64 owlInstance, ref double vertexBuffer, ref Int32 indexBuffer);

		[DllImport(libengine, EntryPoint = "GetVolume")]
		public static extern double GetVolume(Int64 owlInstance, ref double vertexBuffer, ref Int64 indexBuffer);

		[DllImport(libengine, EntryPoint = "GetVolume")]
		public static extern double GetVolume(Int64 owlInstance, IntPtr vertexBuffer, IntPtr indexBuffer);

		public static double GetVolume(Int64 owlInstance)
		{
			return GetVolume(owlInstance, IntPtr.Zero, IntPtr.Zero);
		}

		/// <summary>
		///		GetCenter                                               (https://rdf.bg/gkdoc/index.html?topic=GetCenter&lang=CS64)
		///
		///	This function calculates the center of an instance.
		///	For performance reasons it is beneficial to call it with vertex and index buffer when
		///	the arrays are calculated anyway or Volume and Area are needed.
		///
		///	There are two ways to call GetCenter:
		///		vertexBuffer and indexBuffer are both zero: in this case the instance will be
		///				recalculated when needed. It is expected the client does not
		///				need the arrays itself or there is no performance issue.
		///		vertexBuffer and indexBuffer are both given: the call is placed directly after
		///				updateBuffer calls and no structural change to depending instances have 
		///				been done in between. The transformationMatrix array is not needed,
		///				even if it is being used due to not giving any performance gain to this
		///				operation.
		///
		///	Note: internally the call does not store its results, any optimization based on known
		///		  dependencies between instances need to be implemented on the client.
		///	Note: in case precision is important and vertex array is 32 bit it is advised to
		///		  set vertexBuffer and indexBuffer to 0 even if arrays are existing.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetCenter")]
		public static extern void GetCenter(Int64 owlInstance, ref float vertexBuffer, ref Int32 indexBuffer, out double center);

		[DllImport(libengine, EntryPoint = "GetCenter")]
		public static extern void GetCenter(Int64 owlInstance, ref float vertexBuffer, ref Int32 indexBuffer, [Out] double[] center);

		[DllImport(libengine, EntryPoint = "GetCenter")]
		public static extern void GetCenter(Int64 owlInstance, ref float vertexBuffer, ref Int64 indexBuffer, out double center);

		[DllImport(libengine, EntryPoint = "GetCenter")]
		public static extern void GetCenter(Int64 owlInstance, ref float vertexBuffer, ref Int64 indexBuffer, [Out] double[] center);

		[DllImport(libengine, EntryPoint = "GetCenter")]
		public static extern void GetCenter(Int64 owlInstance, ref double vertexBuffer, ref Int32 indexBuffer, out double center);

		[DllImport(libengine, EntryPoint = "GetCenter")]
		public static extern void GetCenter(Int64 owlInstance, ref double vertexBuffer, ref Int32 indexBuffer, [Out] double[] center);

		[DllImport(libengine, EntryPoint = "GetCenter")]
		public static extern void GetCenter(Int64 owlInstance, ref double vertexBuffer, ref Int64 indexBuffer, out double center);

		[DllImport(libengine, EntryPoint = "GetCenter")]
		public static extern void GetCenter(Int64 owlInstance, ref double vertexBuffer, ref Int64 indexBuffer, [Out] double[] center);

		[DllImport(libengine, EntryPoint = "GetCenter")]
		public static extern void GetCenter(Int64 owlInstance, IntPtr vertexBuffer, IntPtr indexBuffer, out double center);

		[DllImport(libengine, EntryPoint = "GetCenter")]
		public static extern void GetCenter(Int64 owlInstance, IntPtr vertexBuffer, IntPtr indexBuffer, [Out] double[] center);

		public static void GetCenter(Int64 owlInstance, out double center)
		{
			GetCenter(owlInstance, IntPtr.Zero, IntPtr.Zero, out center);
		}

		/// <summary>
		///		GetCentroid                                             (https://rdf.bg/gkdoc/index.html?topic=GetCentroid&lang=CS64)
		///
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetCentroid")]
		public static extern double GetCentroid(Int64 owlInstance, ref float vertexBuffer, ref Int32 indexBuffer, out double centroid);

		[DllImport(libengine, EntryPoint = "GetCentroid")]
		public static extern double GetCentroid(Int64 owlInstance, ref float vertexBuffer, ref Int32 indexBuffer, [Out] double[] centroid);

		[DllImport(libengine, EntryPoint = "GetCentroid")]
		public static extern double GetCentroid(Int64 owlInstance, ref float vertexBuffer, ref Int64 indexBuffer, out double centroid);

		[DllImport(libengine, EntryPoint = "GetCentroid")]
		public static extern double GetCentroid(Int64 owlInstance, ref float vertexBuffer, ref Int64 indexBuffer, [Out] double[] centroid);

		[DllImport(libengine, EntryPoint = "GetCentroid")]
		public static extern double GetCentroid(Int64 owlInstance, ref double vertexBuffer, ref Int32 indexBuffer, out double centroid);

		[DllImport(libengine, EntryPoint = "GetCentroid")]
		public static extern double GetCentroid(Int64 owlInstance, ref double vertexBuffer, ref Int32 indexBuffer, [Out] double[] centroid);

		[DllImport(libengine, EntryPoint = "GetCentroid")]
		public static extern double GetCentroid(Int64 owlInstance, ref double vertexBuffer, ref Int64 indexBuffer, out double centroid);

		[DllImport(libengine, EntryPoint = "GetCentroid")]
		public static extern double GetCentroid(Int64 owlInstance, ref double vertexBuffer, ref Int64 indexBuffer, [Out] double[] centroid);

		[DllImport(libengine, EntryPoint = "GetCentroid")]
		public static extern double GetCentroid(Int64 owlInstance, IntPtr vertexBuffer, IntPtr indexBuffer, out double centroid);

		[DllImport(libengine, EntryPoint = "GetCentroid")]
		public static extern double GetCentroid(Int64 owlInstance, IntPtr vertexBuffer, IntPtr indexBuffer, [Out] double[] centroid);

		public static double GetCentroid(Int64 owlInstance, out double centroid)
		{
			return GetCentroid(owlInstance, IntPtr.Zero, IntPtr.Zero, out centroid);
		}

		/// <summary>
		///		GetConceptualFacePerimeter                              (https://rdf.bg/gkdoc/index.html?topic=GetConceptualFacePerimeter&lang=CS64)
		///
		///	This function returns the perimeter of a given Conceptual Face.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetConceptualFacePerimeter")]
		public static extern double GetConceptualFacePerimeter(Int64 conceptualFace);

		/// <summary>
		///		GetConceptualFaceArea                                   (https://rdf.bg/gkdoc/index.html?topic=GetConceptualFaceArea&lang=CS64)
		///
		///	This function returns the area of a given Conceptual Face. The attributes vertex buffer
		///	and index buffer are optional but will improve performance if defined.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetConceptualFaceArea")]
		public static extern double GetConceptualFaceArea(Int64 conceptualFace, ref float vertexBuffer, ref Int32 indexBuffer);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceArea")]
		public static extern double GetConceptualFaceArea(Int64 conceptualFace, ref float vertexBuffer, ref Int64 indexBuffer);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceArea")]
		public static extern double GetConceptualFaceArea(Int64 conceptualFace, ref double vertexBuffer, ref Int32 indexBuffer);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceArea")]
		public static extern double GetConceptualFaceArea(Int64 conceptualFace, ref double vertexBuffer, ref Int64 indexBuffer);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceArea")]
		public static extern double GetConceptualFaceArea(Int64 conceptualFace, IntPtr vertexBuffer, IntPtr indexBuffer);

		public static double GetConceptualFaceArea(Int64 conceptualFace)
		{
			return GetConceptualFaceArea(conceptualFace, IntPtr.Zero, IntPtr.Zero);
		}

		/// <summary>
		///		SetBoundingBoxReference                                 (https://rdf.bg/gkdoc/index.html?topic=SetBoundingBoxReference&lang=CS64)
		///
		///	This function passes addresses from the hosting application. This enables
		///	the engine to update these values without extra need for API calls. This is
		///	especially of interest because the hosting application is not aware of what
		///	instances are updated and 
		///	The transformationMatrix has 12 double values: _11, _12, _13, _21, _22, _23, 
		///	_31, _32, _33, _41, _42, _43.
		///	The startVector is the leftundernear vector and the endVector is the 
		///	rightupperfar vector, in all cases values are doubles (64 bit).
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetBoundingBoxReference")]
		public static extern void SetBoundingBoxReference(Int64 owlInstance, out double transformationMatrix, out double startVector, out double endVector);

		[DllImport(libengine, EntryPoint = "SetBoundingBoxReference")]
		public static extern void SetBoundingBoxReference(Int64 owlInstance, [Out] double[] transformationMatrix, [Out] double[] startVector, [Out] double[] endVector);

		/// <summary>
		///		GetBoundingBox                                          (https://rdf.bg/gkdoc/index.html?topic=GetBoundingBox&lang=CS64)
		///
		///	When the transformationMatrix is given, it will fill an array of 12 double values.
		///	When the transformationMatrix is left empty and both startVector and endVector are
		///	given the bounding box without transformation is calculated and returned.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetBoundingBox")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool GetBoundingBox(Int64 owlInstance, out double transformationMatrix, out double startVector, out double endVector);

		[DllImport(libengine, EntryPoint = "GetBoundingBox")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool GetBoundingBox(Int64 owlInstance, IntPtr transformationMatrix, out double startVector, out double endVector);

		[DllImport(libengine, EntryPoint = "GetBoundingBox")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool GetBoundingBox(Int64 owlInstance, [Out] double[] transformationMatrix, [Out] double[] startVector, [Out] double[] endVector);

		[DllImport(libengine, EntryPoint = "GetBoundingBox")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool GetBoundingBox(Int64 owlInstance, IntPtr transformationMatrix, [Out] double[] startVector, [Out] double[] endVector);

		[return: MarshalAs(UnmanagedType.U1)]
		public static bool GetBoundingBox(Int64 owlInstance, out double startVector, out double endVector)
		{
			return GetBoundingBox(owlInstance, IntPtr.Zero, out startVector, out endVector);
		}

		/// <summary>
		///		GetRelativeTransformation                               (https://rdf.bg/gkdoc/index.html?topic=GetRelativeTransformation&lang=CS64)
		///
		///	This function returns the relative transformation matrix between two instances, i.e. in practice
		///	this means the matrices connected to the Transformation instances in the path in between.
		///	The matrix is only given when a unique path through inverse relations can be found,
		///	otherwise the identity matrix is returned.
		///	owlInstanceHead is allowed to be not defined, i.e. zero.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetRelativeTransformation")]
		public static extern void GetRelativeTransformation(Int64 owlInstanceHead, Int64 owlInstanceTail, out double transformationMatrix);

		[DllImport(libengine, EntryPoint = "GetRelativeTransformation")]
		public static extern void GetRelativeTransformation(Int64 owlInstanceHead, Int64 owlInstanceTail, [Out] double[] transformationMatrix);

		/// <summary>
		///		GetDistance                                             (https://rdf.bg/gkdoc/index.html?topic=GetDistance&lang=CS64)
		///
		///	This function returns the shortest distance between two instances.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetDistance")]
		public static extern double GetDistance(Int64 firstOwlInstance, Int64 secondOwlInstance, out double pointFirstInstance, out double pointSecondInstance, [param: MarshalAs(UnmanagedType.U1)] bool allowCalculateInstance);

		[DllImport(libengine, EntryPoint = "GetDistance")]
		public static extern double GetDistance(Int64 firstOwlInstance, Int64 secondOwlInstance, IntPtr pointFirstInstance, IntPtr pointSecondInstance, [param: MarshalAs(UnmanagedType.U1)] bool allowCalculateInstance);

		public static double GetDistance(Int64 firstOwlInstance, Int64 secondOwlInstance, out double pointFirstInstance, out double pointSecondInstance)
		{
			return GetDistance(firstOwlInstance, secondOwlInstance, out pointFirstInstance, out pointSecondInstance, true);
		}

		public static double GetDistance(Int64 firstOwlInstance, Int64 secondOwlInstance, IntPtr pointFirstInstance, IntPtr pointSecondInstance)
		{
			return GetDistance(firstOwlInstance, secondOwlInstance, pointFirstInstance, pointSecondInstance, true);
		}

		public static double GetDistance(Int64 firstOwlInstance, Int64 secondOwlInstance)
		{
			return GetDistance(firstOwlInstance, secondOwlInstance, IntPtr.Zero, IntPtr.Zero, true);
		}

		/// <summary>
		///		SetColorOfComponent                                     (https://rdf.bg/gkdoc/index.html?topic=SetColorOfComponent&lang=CS64)
		///
		///	...
		/// </summary>
		public static void SetColorOfComponent(Int64 owlInstanceColorComponent, UInt32 color)
		{
			System.Diagnostics.Debug.Assert(IsInstanceOfClass(owlInstanceColorComponent, "ColorComponent"));

			Int64 model = GetModel(owlInstanceColorComponent);

			string[] rgbwNames = { "R", "G", "B", "W" };
			double[] rgbwValues = RDF.COLOR.GET_COMPONENTS(color);

			for (int i = 0; i < 4; i++)
			{
				SetDatatypeProperty(owlInstanceColorComponent, GetPropertyByName(model, rgbwNames[i]), rgbwValues[i]);
			}
		}

		/// <summary>
		///		GetColorOfComponent                                     (https://rdf.bg/gkdoc/index.html?topic=GetColorOfComponent&lang=CS64)
		///
		///	...
		/// </summary>
		public static UInt32 GetColorOfComponent(Int64 owlInstanceColorComponent)
		{
			System.Diagnostics.Debug.Assert(IsInstanceOfClass(owlInstanceColorComponent, "ColorComponent"));
			Int64 model = GetModel(owlInstanceColorComponent);

			string[] rgbwNames = { "R", "G", "B", "W" };
			double[] rgbwValues = { 0.0, 0.0, 0.0, 0.0 };

			for (int i = 0; i < 4; i++)
			{
				Int64 card = 0;
				IntPtr valuesPtr = IntPtr.Zero;
				GetDatatypeProperty(owlInstanceColorComponent, GetPropertyByName(model, rgbwNames[i]), out valuesPtr, out card);
				if (card == 1)
				{
					double[] values = new double[card];
					System.Runtime.InteropServices.Marshal.Copy(valuesPtr, values, 0, (int)card);
					rgbwValues[i] = values[0];
				}
			}

			return RDF.COLOR.RGBW(rgbwValues);
		}

		/// <summary>
		///		SetColor                                                (https://rdf.bg/gkdoc/index.html?topic=SetColor&lang=CS64)
		///
		///	...
		/// </summary>
		public static void SetColor(Int64 owlInstanceColor, UInt32 ambient, UInt32 diffuse, UInt32 emissive, UInt32 specular)
		{
			System.Diagnostics.Debug.Assert(IsInstanceOfClass(owlInstanceColor, "Color"));

			{
				Int64 card = 0;
				IntPtr valuesPtr = IntPtr.Zero;
				GetObjectProperty(owlInstanceColor, GetPropertyByName(GetModel(owlInstanceColor), "ambient"), out valuesPtr, out card);

				if (card == 1)
				{
					Int64[] values = new Int64[card];
					System.Runtime.InteropServices.Marshal.Copy(valuesPtr, values, 0, (int) card);
					SetColorOfComponent(values[0], ambient);
				}
				else
				{
					SetColorOfComponent(CreateInstance(GetClassByName(GetModel(owlInstanceColor), "ColorComponent")), ambient);
				}
			}

			{
				Int64 card = 0;
				IntPtr valuesPtr = IntPtr.Zero;
				GetObjectProperty(owlInstanceColor, GetPropertyByName(GetModel(owlInstanceColor), "diffuse"), out valuesPtr, out card);

				if (card == 1)
				{
					Int64[] values = new Int64[card];
					System.Runtime.InteropServices.Marshal.Copy(valuesPtr, values, 0, (int) card);
					SetColorOfComponent(values[0], diffuse);
				}
				else
				{
					SetColorOfComponent(CreateInstance(GetClassByName(GetModel(owlInstanceColor), "ColorComponent")), diffuse);
				}
			}

			{
				Int64 card = 0;
				IntPtr valuesPtr = IntPtr.Zero;
				GetObjectProperty(owlInstanceColor, GetPropertyByName(GetModel(owlInstanceColor), "emissive"), out valuesPtr, out card);

				if (card == 1)
				{
					Int64[] values = new Int64[card];
					System.Runtime.InteropServices.Marshal.Copy(valuesPtr, values, 0, (int) card);
					SetColorOfComponent(values[0], emissive);
				}
				else
				{
					SetColorOfComponent(CreateInstance(GetClassByName(GetModel(owlInstanceColor), "ColorComponent")), emissive);
				}
			}

			{
				Int64 card = 0;
				IntPtr valuesPtr = IntPtr.Zero;
				GetObjectProperty(owlInstanceColor, GetPropertyByName(GetModel(owlInstanceColor), "specular"), out valuesPtr, out card);

				if (card == 1)
				{
					Int64[] values = new Int64[card];
					System.Runtime.InteropServices.Marshal.Copy(valuesPtr, values, 0, (int) card);
					SetColorOfComponent(values[0], specular);
				}
				else
				{
					SetColorOfComponent(CreateInstance(GetClassByName(GetModel(owlInstanceColor), "ColorComponent")), specular);
				}
			}
		}

		/// <summary>
		///		GetColor                                                (https://rdf.bg/gkdoc/index.html?topic=GetColor&lang=CS64)
		///
		///	...
		/// </summary>
		public static void GetColor(Int64 owlInstanceColor, out UInt32 ambient, out UInt32 diffuse, out UInt32 emissive, out UInt32 specular)
		{
			System.Diagnostics.Debug.Assert(IsInstanceOfClass(owlInstanceColor, "Color"));

			GetDefaultColor(GetModel(owlInstanceColor), out ambient, out diffuse, out emissive, out specular);

			string[] componentNames = { "ambient", "diffuse", "emissive", "specular" };
			UInt32[] componentColors = { ambient, diffuse, emissive, specular };

			for (int i = 0; i < 4; i++)
			{
				if (componentColors[i] != 0)
				{
					Int64 card = 0;
					IntPtr valuesPtr = IntPtr.Zero;
					GetObjectProperty(owlInstanceColor, GetPropertyByName(GetModel(owlInstanceColor), componentNames[i]), out valuesPtr, out card);

					if (card == 1)
					{
						Int64[] values = new Int64[card];
						System.Runtime.InteropServices.Marshal.Copy(valuesPtr, values, 0, (int) card);
						Int64 owlInstanceColorComponent = values[0];
						componentColors[i] = GetColorOfComponent(owlInstanceColorComponent);
					}
				}
			}
		}

		/// <summary>
		///		SetMaterialColor                                        (https://rdf.bg/gkdoc/index.html?topic=SetMaterialColor&lang=CS64)
		///
		///	This function defines the color definition of any material instance.
		/// </summary>
		public static void SetMaterialColor(Int64 owlInstanceMaterial, UInt32 ambient, UInt32 diffuse, UInt32 emissive, UInt32 specular)
		{
			Int64 card = 0;
			IntPtr valuesPtr = IntPtr.Zero;
			GetObjectProperty(owlInstanceMaterial, GetPropertyByName(GetModel(owlInstanceMaterial), "color"), out valuesPtr, out card);

			if (card == 1)
			{
				Int64[] values = new Int64[card];
				System.Runtime.InteropServices.Marshal.Copy(valuesPtr, values, 0, (int) card);
				SetColor(values[0], ambient, diffuse, emissive, specular);
			}
			else
			{
				SetColor(CreateInstance(GetClassByName(GetModel(owlInstanceMaterial), "color")), ambient, diffuse, emissive, specular);
			}
		}

		/// <summary>
		///		GetMaterialColor                                        (https://rdf.bg/gkdoc/index.html?topic=GetMaterialColor&lang=CS64)
		///
		///	This function returns the color definition of any material instance. It will return default material
		///	in case the material does not have that specific color component defined.
		/// </summary>
		public static void GetMaterialColor(Int64 owlInstanceMaterial, out UInt32 ambient, out UInt32 diffuse, out UInt32 emissive, out UInt32 specular)
		{
			System.Diagnostics.Debug.Assert(IsInstanceOfClass(owlInstanceMaterial, "Material"));

			GetDefaultColor(GetModel(owlInstanceMaterial), out ambient, out diffuse, out emissive, out specular);

			Int64 card = 0;
			IntPtr valuesPtr = IntPtr.Zero;
			GetObjectProperty(owlInstanceMaterial, GetPropertyByName(GetModel(owlInstanceMaterial), "color"), out valuesPtr, out card);

			if (card == 1)
			{
				Int64[] values = new Int64[card];
				System.Runtime.InteropServices.Marshal.Copy(valuesPtr, values, 0, (int) card);
				if (values[0] != 0)
				{
					GetColor(values[0], out ambient, out diffuse, out emissive, out specular);
				}
			}
		}

		/// <summary>
		///		GetMaterialColorAmbient                                 (https://rdf.bg/gkdoc/index.html?topic=GetMaterialColorAmbient&lang=CS64)
		///
		///	...
		/// </summary>
		public static UInt32 GetMaterialColorAmbient(Int64 owlInstanceMaterial)
		{
			UInt32 ambient = 0, diffuse = 0, emissive = 0, specular = 0;
			GetMaterialColor(owlInstanceMaterial, out ambient, out diffuse, out emissive, out specular);
			return ambient;
		}

		/// <summary>
		///		GetMaterialColorDiffuse                                 (https://rdf.bg/gkdoc/index.html?topic=GetMaterialColorDiffuse&lang=CS64)
		///
		///	...
		/// </summary>
		public static UInt32 GetMaterialColorDiffuse(Int64 owlInstanceMaterial)
		{
			UInt32 ambient = 0, diffuse = 0, emissive = 0, specular = 0;
			GetMaterialColor(owlInstanceMaterial, out ambient, out diffuse, out emissive, out specular);
			return diffuse;
		}

		/// <summary>
		///		GetMaterialColorEmissive                                (https://rdf.bg/gkdoc/index.html?topic=GetMaterialColorEmissive&lang=CS64)
		///
		///	...
		/// </summary>
		public static UInt32 GetMaterialColorEmissive(Int64 owlInstanceMaterial)
		{
			UInt32 ambient = 0, diffuse = 0, emissive = 0, specular = 0;
			GetMaterialColor(owlInstanceMaterial, out ambient, out diffuse, out emissive, out specular);
			return emissive;
		}

		/// <summary>
		///		GetMaterialColorSpecular                                (https://rdf.bg/gkdoc/index.html?topic=GetMaterialColorSpecular&lang=CS64)
		///
		///	...
		/// </summary>
		public static UInt32 GetMaterialColorSpecular(Int64 owlInstanceMaterial)
		{
			UInt32 ambient = 0, diffuse = 0, emissive = 0, specular = 0;
			GetMaterialColor(owlInstanceMaterial, out ambient, out diffuse, out emissive, out specular);
			return specular;
		}

		/// <summary>
		///		GetVertexColor                                          (https://rdf.bg/gkdoc/index.html?topic=GetVertexColor&lang=CS64)
		///
		///	Returns vertex color
		///	requiredColor is one of the control vertex data bits applied to colors (FORMAT_VERTEX_COLOR...) 
		///	If vertex format does provide required color, the model default color will be used
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, out UInt32 diffuse, out UInt32 emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, out UInt32 diffuse, out UInt32 emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, out UInt32 diffuse, IntPtr emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, out UInt32 diffuse, IntPtr emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, IntPtr diffuse, out UInt32 emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, IntPtr diffuse, out UInt32 emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, IntPtr diffuse, IntPtr emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, IntPtr diffuse, IntPtr emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, out UInt32 diffuse, out UInt32 emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, out UInt32 diffuse, out UInt32 emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, out UInt32 diffuse, IntPtr emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, out UInt32 diffuse, IntPtr emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, IntPtr diffuse, out UInt32 emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, IntPtr diffuse, out UInt32 emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, IntPtr diffuse, IntPtr emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, IntPtr diffuse, IntPtr emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, out UInt32 diffuse, out UInt32 emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, out UInt32 diffuse, out UInt32 emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, out UInt32 diffuse, IntPtr emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, out UInt32 diffuse, IntPtr emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, IntPtr diffuse, out UInt32 emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, IntPtr diffuse, out UInt32 emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, IntPtr diffuse, IntPtr emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, out UInt32 ambient, IntPtr diffuse, IntPtr emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, out UInt32 diffuse, out UInt32 emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, out UInt32 diffuse, out UInt32 emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, out UInt32 diffuse, IntPtr emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, out UInt32 diffuse, IntPtr emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, IntPtr diffuse, out UInt32 emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, IntPtr diffuse, out UInt32 emissive, IntPtr specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, IntPtr diffuse, IntPtr emissive, out UInt32 specular);

		[DllImport(libengine, EntryPoint = "GetVertexColor")]
		public static extern void GetVertexColor(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting, IntPtr ambient, IntPtr diffuse, IntPtr emissive, IntPtr specular);

		/// <summary>
		///		GetVertexColorAmbient                                   (https://rdf.bg/gkdoc/index.html?topic=GetVertexColorAmbient&lang=CS64)
		///
		///	...
		/// </summary>
		public static UInt32 GetVertexColorAmbient(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting)
		{
			UInt32 ambient = 0, diffuse = 0, emissive = 0, specular = 0;
			GetVertexColor(model, ref vertexBuffer, vertexIndex, setting, out ambient, out diffuse, out emissive, out specular);
			return ambient;
		}

		public static UInt32 GetVertexColorAmbient(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting)
		{
			UInt32 ambient = 0, diffuse = 0, emissive = 0, specular = 0;
			GetVertexColor(model, ref vertexBuffer, vertexIndex, setting, out ambient, out diffuse, out emissive, out specular);
			return ambient;
		}

		/// <summary>
		///		GetVertexColorDiffuse                                   (https://rdf.bg/gkdoc/index.html?topic=GetVertexColorDiffuse&lang=CS64)
		///
		///	...
		/// </summary>
		public static UInt32 GetVertexColorDiffuse(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting)
		{
			UInt32 ambient = 0, diffuse = 0, emissive = 0, specular = 0;
			GetVertexColor(model, ref vertexBuffer, vertexIndex, setting, out ambient, out diffuse, out emissive, out specular);
			return diffuse;
		}

		public static UInt32 GetVertexColorDiffuse(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting)
		{
			UInt32 ambient = 0, diffuse = 0, emissive = 0, specular = 0;
			GetVertexColor(model, ref vertexBuffer, vertexIndex, setting, out ambient, out diffuse, out emissive, out specular);
			return diffuse;
		}

		/// <summary>
		///		GetVertexColorEmissive                                  (https://rdf.bg/gkdoc/index.html?topic=GetVertexColorEmissive&lang=CS64)
		///
		///	...
		/// </summary>
		public static UInt32 GetVertexColorEmissive(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting)
		{
			UInt32 ambient = 0, diffuse = 0, emissive = 0, specular = 0;
			GetVertexColor(model, ref vertexBuffer, vertexIndex, setting, out ambient, out diffuse, out emissive, out specular);
			return emissive;
		}

		public static UInt32 GetVertexColorEmissive(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting)
		{
			UInt32 ambient = 0, diffuse = 0, emissive = 0, specular = 0;
			GetVertexColor(model, ref vertexBuffer, vertexIndex, setting, out ambient, out diffuse, out emissive, out specular);
			return emissive;
		}

		/// <summary>
		///		GetVertexColorSpecular                                  (https://rdf.bg/gkdoc/index.html?topic=GetVertexColorSpecular&lang=CS64)
		///
		///	...
		/// </summary>
		public static UInt32 GetVertexColorSpecular(Int64 model, ref float vertexBuffer, Int64 vertexIndex, Int64 setting)
		{
			UInt32 ambient = 0, diffuse = 0, emissive = 0, specular = 0;
			GetVertexColor(model, ref vertexBuffer, vertexIndex, setting, out ambient, out diffuse, out emissive, out specular);
			return specular;
		}

		public static UInt32 GetVertexColorSpecular(Int64 model, ref double vertexBuffer, Int64 vertexIndex, Int64 setting)
		{
			UInt32 ambient = 0, diffuse = 0, emissive = 0, specular = 0;
			GetVertexColor(model, ref vertexBuffer, vertexIndex, setting, out ambient, out diffuse, out emissive, out specular);
			return specular;
		}

		//
		//  Deprecated API Calls
		//

		/// <summary>
		///		GetConceptualFaceEx                                     (https://rdf.bg/gkdoc/index.html?topic=GetConceptualFaceEx___&lang=CS64)
		///
		///	Please rename GetConceptualFaceEx into GetConceptualFace.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, out Int64 startIndexTriangles, out Int64 noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, out Int64 startIndexLines, out Int64 noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, out Int64 startIndexPoints, out Int64 noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, out Int64 startIndexFacePolygons, out Int64 noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, out Int64 startIndexConceptualFacePolygons, out Int64 noIndicesConceptualFacePolygons);

		[DllImport(libengine, EntryPoint = "GetConceptualFaceEx")]
		public static extern Int64 GetConceptualFaceEx(Int64 owlInstance, Int64 index, IntPtr startIndexTriangles, IntPtr noIndicesTriangles, IntPtr startIndexLines, IntPtr noIndicesLines, IntPtr startIndexPoints, IntPtr noIndicesPoints, IntPtr startIndexFacePolygons, IntPtr noIndicesFacePolygons, IntPtr startIndexConceptualFacePolygons, IntPtr noIndicesConceptualFacePolygons);

		/// <summary>
		///		GetTriangles                                            (https://rdf.bg/gkdoc/index.html?topic=GetTriangles___&lang=CS64)
		///
		///	This call is deprecated as it became trivial and will be removed by end of 2022. The result from CalculateInstance exclusively exists of the relevant triangles when
		///	SetFormat() is setting bit 8 and unsetting with bit 9, 10, 12 and 13 
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetTriangles")]
		public static extern void GetTriangles(Int64 owlInstance, out Int64 startIndex, out Int64 noTriangles, out Int64 startVertex, out Int64 firstNotUsedVertex);

		/// <summary>
		///		GetLines                                                (https://rdf.bg/gkdoc/index.html?topic=GetLines___&lang=CS64)
		///
		///	This call is deprecated as it became trivial and will be removed by end of 2022. The result from CalculateInstance exclusively exists of the relevant lines when
		///	SetFormat() is setting bit 9 and unsetting with bit 8, 10, 12 and 13 
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetLines")]
		public static extern void GetLines(Int64 owlInstance, out Int64 startIndex, out Int64 noLines, out Int64 startVertex, out Int64 firstNotUsedVertex);

		/// <summary>
		///		GetPoints                                               (https://rdf.bg/gkdoc/index.html?topic=GetPoints___&lang=CS64)
		///
		///	This call is deprecated as it became trivial and will be removed by end of 2022. The result from CalculateInstance exclusively exists of the relevant points when
		///	SetFormat() is setting bit 10 and unsetting with bit 8, 9, 12 and 13 
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetPoints")]
		public static extern void GetPoints(Int64 owlInstance, out Int64 startIndex, out Int64 noPoints, out Int64 startVertex, out Int64 firstNotUsedVertex);

		/// <summary>
		///		GetPropertyRestrictionsConsolidated                     (https://rdf.bg/gkdoc/index.html?topic=GetPropertyRestrictionsConsolidated___&lang=CS64)
		///
		///	This call is deprecated and will be removed by end of 2022. Please use the call GetClassPropertyAggregatedCardinalityRestriction instead,
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetPropertyRestrictionsConsolidated")]
		public static extern void GetPropertyRestrictionsConsolidated(Int64 owlClass, Int64 rdfProperty, out Int64 minCard, out Int64 maxCard);

		[DllImport(libengine, EntryPoint = "GetPropertyRestrictionsConsolidated")]
		public static extern void GetPropertyRestrictionsConsolidated(Int64 owlClass, Int64 rdfProperty, IntPtr minCard, IntPtr maxCard);

		/// <summary>
		///		IsGeometryType                                          (https://rdf.bg/gkdoc/index.html?topic=IsGeometryType___&lang=CS64)
		///
		///	This call is deprecated and will be removed by end of 2022. Please use the call GetGeometryClass instead, rename the function name
		///	and interpret non-zero as true and zero as false.
		/// </summary>
		[DllImport(libengine, EntryPoint = "IsGeometryType")]
		[return: MarshalAs(UnmanagedType.U1)]
		public static extern bool IsGeometryType(Int64 owlClass);

		/// <summary>
		///		SetObjectTypeProperty                                   (https://rdf.bg/gkdoc/index.html?topic=SetObjectTypeProperty___&lang=CS64)
		///
		///	This call is deprecated and will be removed by end of 2022. Please use the call SetObjectProperty instead, just rename the function name.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetObjectTypeProperty")]
		public static extern Int64 SetObjectTypeProperty(Int64 owlInstance, Int64 owlObjectProperty, ref Int64 values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetObjectTypeProperty")]
		public static extern Int64 SetObjectTypeProperty(Int64 owlInstance, Int64 owlObjectProperty, Int64[] values, Int64 card);

		/// <summary>
		///		GetObjectTypeProperty                                   (https://rdf.bg/gkdoc/index.html?topic=GetObjectTypeProperty___&lang=CS64)
		///
		///	This call is deprecated and will be removed by end of 2022. Please use the call GetObjectProperty instead, just rename the function name.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetObjectTypeProperty")]
		public static extern Int64 GetObjectTypeProperty(Int64 owlInstance, Int64 owlObjectProperty, out IntPtr values, out Int64 card);

		/// <summary>
		///		SetDataTypeProperty                                     (https://rdf.bg/gkdoc/index.html?topic=SetDataTypeProperty___&lang=CS64)
		///
		///	This call is deprecated and will be removed by end of 2022. Please use the call SetDatatypeProperty instead, just rename the function name.
		/// </summary>
		[DllImport(libengine, EntryPoint = "SetDataTypeProperty")]
		public static extern Int64 SetDataTypeProperty(Int64 owlInstance, Int64 owlDatatypeProperty, ref byte values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDataTypeProperty")]
		public static extern Int64 SetDataTypeProperty(Int64 owlInstance, Int64 owlDatatypeProperty, byte[] values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDataTypeProperty")]
		public static extern Int64 SetDataTypeProperty(Int64 owlInstance, Int64 owlDatatypeProperty, ref Int64 values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDataTypeProperty")]
		public static extern Int64 SetDataTypeProperty(Int64 owlInstance, Int64 owlDatatypeProperty, Int64[] values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDataTypeProperty")]
		public static extern Int64 SetDataTypeProperty(Int64 owlInstance, Int64 owlDatatypeProperty, ref double values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDataTypeProperty")]
		public static extern Int64 SetDataTypeProperty(Int64 owlInstance, Int64 owlDatatypeProperty, double[] values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDataTypeProperty")]
		public static extern Int64 SetDataTypeProperty(Int64 owlInstance, Int64 owlDatatypeProperty, ref string values, Int64 card);

		[DllImport(libengine, EntryPoint = "SetDataTypeProperty")]
		public static extern Int64 SetDataTypeProperty(Int64 owlInstance, Int64 owlDatatypeProperty, string[] values, Int64 card);

		/// <summary>
		///		GetDataTypeProperty                                     (https://rdf.bg/gkdoc/index.html?topic=GetDataTypeProperty___&lang=CS64)
		///
		///	This call is deprecated and will be removed by end of 2022. Please use the call GetDatatypeProperty instead, just rename the function name.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetDataTypeProperty")]
		public static extern Int64 GetDataTypeProperty(Int64 owlInstance, Int64 owlDatatypeProperty, out IntPtr values, out Int64 card);

		/// <summary>
		///		InstanceCopyCreated                                     (https://rdf.bg/gkdoc/index.html?topic=InstanceCopyCreated___&lang=CS64)
		///
		///	This call is deprecated as the Copy concept is also deprecated and will be removed by end of 2022.
		/// </summary>
		[DllImport(libengine, EntryPoint = "InstanceCopyCreated")]
		public static extern void InstanceCopyCreated(Int64 owlInstance);

		/// <summary>
		///		GetPropertyByNameAndType                                (https://rdf.bg/gkdoc/index.html?topic=GetPropertyByNameAndType___&lang=CS64)
		///
		///	This call is deprecated and will be removed by end of 2022.
		///	Please use the call GetPropertyByName(Ex)/GetPropertyByNameW(Ex) + GetPropertyType(Ex) instead, just rename the function name.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetPropertyByNameAndType")]
		public static extern Int64 GetPropertyByNameAndType(Int64 model, string name, Int64 rdfPropertyType);

		[DllImport(libengine, EntryPoint = "GetPropertyByNameAndType")]
		public static extern Int64 GetPropertyByNameAndType(Int64 model, byte[] name, Int64 rdfPropertyType);

		/// <summary>
		///		GetParentsByIterator                                    (https://rdf.bg/gkdoc/index.html?topic=GetParentsByIterator___&lang=CS64)
		///
		///	Returns the next parent of the class or property.
		///	If input parent is zero, the handle will point to the first relevant parent.
		///	If all parent are past (or no relevant parent are found), the function will return 0.
		/// </summary>
		[DllImport(libengine, EntryPoint = "GetParentsByIterator")]
		public static extern Int64 GetParentsByIterator(Int64 owlClassOrRdfProperty, Int64 parentOwlClassOrRdfProperty);
	}
}
