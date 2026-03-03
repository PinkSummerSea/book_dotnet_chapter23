using System;
using AutoLot.Dal.Repos.Base;

namespace AutoLot.Dal.Repos.Interfaces;

public interface ICarRepo:ITemporalTableBaseRepo<Car>
{
    IEnumerable<Car> GetAllBy(int makeId);
    string GetPetName(int id);
}
