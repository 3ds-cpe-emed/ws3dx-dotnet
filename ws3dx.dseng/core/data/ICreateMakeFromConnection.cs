//------------------------------------------------------------------------------------------------------------------------------------
// Copyright 2022 Dassault Systèmes - CPE EMED
//
// Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation
// files (the "Software"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify,
// merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished
// to do so, subject to the following conditions:
//
// The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.
//
// THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES 
// OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS
// BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
//------------------------------------------------------------------------------------------------------------------------------------
// SDK Compatibility History
// Updated for dseng 2027x GA; includes cumulative updates since 2025x GA.
// Summary: Defines Make From creation data for supported resource types and quantity dimensions.
//------------------------------------------------------------------------------------------------------------------------------------

using ws3dx.dseng.data.impl;
using ws3dx.serialization.attribute;
using ws3dx.shared.data;
namespace ws3dx.dseng.data
{
   [ConcreteInterfaceImpConverter(typeof(CreateMakeFromConnection))]
   public interface ICreateMakeFromConnection
   {
      /// <summary>
      /// Gets or sets the child Raw Material, Physical Product, or Formulated Product resource.
      /// </summary>
      public ITypedUriIdentifier Resource { get; set; }

      /// <summary>
      /// Gets or sets the quantity details. Quantity magnitude, unit, and value are required for Raw Materials and
      /// Formulated Products with dimensions other than Rectangular Area.
      /// A Physical Product does not require a unit of measure for the quantity.
      /// </summary>
      public IQuantity Quantity { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      ///		
      /// Reference name Example: Reference Name
      ///
      /// </summary>
      ///----------------------------------------------------------------
      public string ReferenceName { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      ///		
      /// As required flag Example: false
      ///
      /// </summary>
      ///----------------------------------------------------------------
      public string AsRequired { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      ///		
      /// Length measurement. Required when creating a Make From connection to a Raw Material with the Rectangular Area
      /// dimension. The quantity includes its unit of measure, dimension, and value; for example, ANGSTROM,
      /// Rectangular_Area, and 20.0.
      ///
      /// </summary>
      ///----------------------------------------------------------------
      public IQuantity Length { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      /// 
      /// Width measurement. Required when creating a Make From connection to a Raw Material with the Rectangular Area
      /// dimension. The quantity includes its unit of measure, dimension, and value; for example, ANGSTROM,
      /// Rectangular_Area, and 20.0.
      /// 
      /// </summary>
      /// ----------------------------------------------------------------
      public IQuantity Width { get; set; }
   }
}