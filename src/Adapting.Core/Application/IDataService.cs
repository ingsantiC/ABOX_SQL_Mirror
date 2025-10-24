// <copyright file="IDataService.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2009-04-24</date>
// <summary>IDataService</summary>

namespace Adapting.Core.Application
{
    using System.Collections.Generic;
    using Common.Interfaces;

    public interface IDataService : IService
    {
        void LoadBasicData();

        void LoadBasicData(bool loadExamples);

        void RunScripts(IEnumerable<string> creationScripts, IEnumerable<string> deletionScripts);
    }
}