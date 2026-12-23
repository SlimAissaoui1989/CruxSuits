using System;
using System.Collections.Generic;
using System.Text;
using CruxSuits.Services.ReferenceDatas.Tests.BddTests;
using Reqnroll;

namespace CruxSuits.Services.Tests.ReferenceDatas.BddTests;

[Binding]
public class ReferenceDatasBddHooks
{
    [AfterTestRun]
    public static Task StopSharedApi() => ReferenceDatasBddFixture.DisposeSharedAsync();
}
