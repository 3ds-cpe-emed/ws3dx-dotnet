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
using System.Collections.Generic;
using System.Threading.Tasks;
using ws3dx.authentication.data;
using ws3dx.core.service;
using ws3dx.dsmfg.data;

namespace ws3dx.dsmfg.service
{
    // SDK Service
    public class AssignmentFilterService : EnoviaBaseService
    {
        private const string BASE_RESOURCE = "/resources/v1/modeler/dsmfg/";

        public AssignmentFilterService(string enoviaService, IPassportAuthentication passport) : this(enoviaService, passport, null)
        {
        }

        public AssignmentFilterService(string enoviaService, IPassportAuthentication passport, System.Func<string, string> endpointResolver) : base(enoviaService, passport, endpointResolver)
        {
        }

        protected string GetBaseResource()
        {
            return BASE_RESOURCE;
        }


        ///---------------------------------------------------------------------------------------------
        /// <summary>
        /// Locate and Get Manufacturing Item from the Assignment filter with the specified engineering
        /// occurrences.
        /// </summary>
        ///---------------------------------------------------------------------------------------------
        /// <remarks>
        /// (POST) dsmfg:AssignmentFilter/locate
        /// </remarks>
        ///---------------------------------------------------------------------------------------------
        /// <param name="request">
        /// </param>
        ///---------------------------------------------------------------------------------------------
        public async Task<IEnumerable<ILocateAssignmentFilterResponse>> LocateFromAssignmentFilter(ILocateAssignmentFilterRequestV1 request)
        {
            string resourceURI = $"{GetBaseResource()}dsmfg:AssignmentFilter/locate";

            return await PostCollectionFromResponseMemberProperty<ILocateAssignmentFilterResponse, ILocateAssignmentFilterRequestV1>(resourceURI, request);
        }

        ///---------------------------------------------------------------------------------------------
        /// <summary>
        /// Locate and Get Manufacturing Item from the Assignment filter with the specified engineering
        /// occurrences.
        /// </summary>
        ///---------------------------------------------------------------------------------------------
        /// <remarks>
        /// (POST) dsmfg:AssignmentFilter/locate
        /// </remarks>
        ///---------------------------------------------------------------------------------------------
        /// <param name="request">
        /// </param>
        ///---------------------------------------------------------------------------------------------
        public async Task<IEnumerable<ILocateAssignmentFilterResponse>> LocateFromAssignmentFilter(ILocateAssignmentFilterRequest request)
        {
            string resourceURI = $"{GetBaseResource()}dsmfg:AssignmentFilter/locate";

            return await PostCollectionFromResponseMemberProperty<ILocateAssignmentFilterResponse, ILocateAssignmentFilterRequest>(resourceURI, request);
        }
    }
}