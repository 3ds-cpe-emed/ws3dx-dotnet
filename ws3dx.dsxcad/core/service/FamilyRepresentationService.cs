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
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ws3dx.authentication.data;
using ws3dx.core.service;
using ws3dx.dsxcad.data;
using ws3dx.shared.data;
using ws3dx.shared.utils;
using ws3dx.utils.search;

namespace ws3dx.dsxcad.service
{
    // SDK Service
    public class FamilyRepresentationService : SearchService
    {
        private const string BASE_RESOURCE = "/resources/v1/modeler/dsxcad/";

        public FamilyRepresentationService(string enoviaService, IPassportAuthentication passport) : this(enoviaService, passport, null)
        {
        }

        public FamilyRepresentationService(string enoviaService, IPassportAuthentication passport, System.Func<string, string> endpointResolver) : base(enoviaService, passport, endpointResolver)
        {
        }

        protected string GetBaseResource()
        {
            return BASE_RESOURCE;
        }

        #region SearchService overrides
        protected override string GetSearchResource()
        {
            return $"{GetBaseResource()}dsxcad:FamilyRepresentation/Search";
        }

        protected override IEnumerable<Type> SearchConstraintTypes()
        {
            return new List<Type>() { typeof(IXCADFamilyRepMask), typeof(IXCADFamilyRepBasicMask), typeof(IXCADFamilyRepDetailMask) };
        }

        protected override string GetSearchSkipParamName()
        {
            return "$skip";
        }

        protected override string GetSearchTopParamName()
        {
            return "$top";
        }

        protected override string GetSearchCriteriaParamName()
        {
            return "$searchStr";
        }

        public async Task<IList<T>> Search<T>(SearchQuery searchQuery)
        {
            return await SearchCollection<T>("member", searchQuery);
        }

        public async Task<IList<T>> Search<T>(SearchQuery searchQuery, long _skip, long _top)
        {
            return await SearchCollection<T>("member", searchQuery, _skip, _top);
        }
        #endregion

        ///---------------------------------------------------------------------------------------------
        /// <summary>
        /// Gets a download ticket for an existing family representation authoring file
        /// </summary>
        ///---------------------------------------------------------------------------------------------
        /// <remarks>
        /// (POST) dsxcad:FamilyRepresentation/{ID}/dsxcad:AuthoringFile/DownloadTicket
        /// </remarks>
        ///---------------------------------------------------------------------------------------------
        /// <param name="familyRepId">
        /// dsxcad:FamilyRepresentation object ID
        /// </param>
        /// <param name="request">
        /// </param>
        ///---------------------------------------------------------------------------------------------
        public async Task<IFileDownloadTicket> GetAuthoringFileDownloadTicket(string familyRepId, IAddEmpty request)
        {
            string resourceURI = $"{GetBaseResource()}dsxcad:FamilyRepresentation/{familyRepId}/dsxcad:AuthoringFile/DownloadTicket";

            return await PostIndividual<IFileDownloadTicket, IAddEmpty>(resourceURI, request);
        }

        ///---------------------------------------------------------------------------------------------
        /// <summary>
        /// Gets a CAD Authoring File of an dsxcad:FamilyRepresentation
        /// </summary>
        ///---------------------------------------------------------------------------------------------
        /// <remarks>
        /// (GET) dsxcad:FamilyRepresentation/{ID}/dsxcad:AuthoringFile
        /// </remarks>
        ///---------------------------------------------------------------------------------------------
        /// <param name="familyRepId">
        /// dsxcad:FamilyRepresentation object ID
        /// </param>
        ///---------------------------------------------------------------------------------------------
        public async Task<IEnumerable<IAuthoringFileMask>> GetAuthoringFile(string familyRepId)
        {
            string resourceURI = $"{GetBaseResource()}dsxcad:FamilyRepresentation/{familyRepId}/dsxcad:AuthoringFile";

            return await GetCollectionFromResponseMemberProperty<IAuthoringFileMask>(resourceURI);
        }

        ///---------------------------------------------------------------------------------------------
        /// <summary>
        /// Locate the family from an Engineering Item by completing the dependency link
        /// </summary>
        ///---------------------------------------------------------------------------------------------
        /// <remarks>
        /// (POST) dsxcad:FamilyRepresentation/locate
        /// </remarks>
        ///---------------------------------------------------------------------------------------------
        /// <param name="request">
        /// </param>
        ///---------------------------------------------------------------------------------------------
        public async Task<IRepresentationIdentifiers> Locate(ITypedUriIdentifier[] request)
        {
            string resourceURI = $"{GetBaseResource()}dsxcad:FamilyRepresentation/locate";

            return await PostIndividual<IRepresentationIdentifiers, ITypedUriIdentifier[]>(resourceURI, request);
        }

        ///---------------------------------------------------------------------------------------------
        /// <summary>
        /// Gets a Family
        /// </summary>
        ///---------------------------------------------------------------------------------------------
        /// <remarks>
        /// (GET) dsxcad:FamilyRepresentation/{ID}
        /// </remarks>
        ///---------------------------------------------------------------------------------------------
        /// <param name="familyRepId">
        /// dsxcad:FamilyRepresentation object ID
        /// </param>
        ///---------------------------------------------------------------------------------------------
        public async Task<T> Get<T>(string familyRepId)
        {
            GenericParameterConstraintUtils.CheckConstraints(typeof(T), new Type[] { typeof(IXCADFamilyRepMask), typeof(IXCADFamilyRepBasicMask), typeof(IXCADFamilyRepDetailMask) });

            string resourceURI = $"{GetBaseResource()}dsxcad:FamilyRepresentation/{familyRepId}";

            return await GetIndividualFromResponseMemberProperty<T>(resourceURI);
        }

        ///---------------------------------------------------------------------------------------------
        /// <summary>
        /// Gets a CAD Extension of an dsxcad:FamilyRepresentation
        /// </summary>
        ///---------------------------------------------------------------------------------------------
        /// <remarks>
        /// (GET) dsxcad:FamilyRepresentation/{ID}/dsxcad:xCADAttributes
        /// </remarks>
        ///---------------------------------------------------------------------------------------------
        /// <param name="familyRepId">
        /// dsxcad:FamilyRepresentation object ID
        /// </param>
        ///---------------------------------------------------------------------------------------------
        public async Task<IXCADAttributesMask> GetXCADAttributes(string familyRepId)
        {
            string resourceURI = $"{GetBaseResource()}dsxcad:FamilyRepresentation/{familyRepId}/dsxcad:xCADAttributes";

            return await GetIndividualFromResponseMemberProperty<IXCADAttributesMask>(resourceURI);
        }
    }
}