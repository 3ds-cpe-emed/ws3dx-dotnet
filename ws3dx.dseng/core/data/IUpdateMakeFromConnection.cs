//------------------------------------------------------------------------------------------------------------------------------------
// Copyright 2022-2026 Dassault Systèmes - CPE EMED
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
//------------------------------------------------------------------------------------------------------------------------------------
// SDK Compatibility History
// Updated for dseng 2027x GA; includes cumulative updates since 2025x GA.
// Summary: Defines quantity, reference name, and rectangular dimension updates for Make From connections.
//------------------------------------------------------------------------------------------------------------------------------------

using System.Collections.Generic;
using ws3dx.dseng.data.impl;
using ws3dx.serialization.attribute;
namespace ws3dx.dseng.data
{
   [ConcreteInterfaceImpConverter(typeof(UpdateMakeFromConnection))]
   public interface IUpdateMakeFromConnection
   {
      ///----------------------------------------------------------------
      /// <summary>
      ///		
      /// connection cestamp Example: BB5C825601490400665EDD2B000000C0
      ///
      /// </summary>
      ///----------------------------------------------------------------
      public string Cestamp { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      ///		
      /// As required flag Example: true
      ///
      /// </summary>
      ///----------------------------------------------------------------
      public string AsRequired { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      ///		
      /// Reference name Example: Reference-update
      ///
      /// </summary>
      ///----------------------------------------------------------------
      public string ReferenceName { get; set; }

      /// <summary>
      /// Gets or sets quantity updates for Raw Materials or Formulated Products with non-Rectangular Area dimensions.
      /// </summary>
      public IList<IQuantity> Quantity { get; set; }

      ///----------------------------------------------------------------
      /// <summary>
      /// 
      /// Updated length measurement for a Raw Material with the Rectangular Area dimension. The quantity includes its
      /// unit of measure, dimension, and value; for example, ANGSTROM, Rectangular_Area, and 20.0.
      /// 
      /// </summary>
      ///----------------------------------------------------------------
      public IList<IQuantity> Length { get; set; }

      ///----------------------------------------------------------------   
      /// <summary>
      /// 
      /// Updated width measurement for a Raw Material with the Rectangular Area dimension. The quantity includes its
      /// unit of measure, dimension, and value; for example, ANGSTROM, Rectangular_Area, and 20.0.
      /// 
      /// </summary>
      /// 
      public IList<IQuantity> Width { get; set; }
   }
}