// Decompiled with JetBrains decompiler
// Type: Nop.Plugin.Misc.HireManagement.Data.Mapping.HireManagementNameCompatibility
// Assembly: Nop.Plugin.Misc.HireManagement, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: C4387E54-DB40-401E-BBC2-AD5B4FB55A31
// Assembly location: D:\nopcommerce\Plugins\81053_4005716_Misc.HireManagement\Nop.Plugin.Misc.HireManagement.dll

using Nop.Data.Mapping;
using Nop.Plugin.Misc.HireManagement.Domain;
using System;
using System.Collections.Generic;

#nullable disable
namespace Nop.Plugin.Misc.HireManagement.Data.Mapping;

public class HireManagementNameCompatibility : INameCompatibility
{
  public Dictionary<Type, string> TableNames
  {
    get
    {
      return new Dictionary<Type, string>()
      {
        [typeof (HireBookingRecord)] = "HireBookingRecord"
      };
    }
  }

  public Dictionary<(Type, string), string> ColumnName => new Dictionary<(Type, string), string>();
}
