using System;
using System.Collections.Generic;
using System.IO;
using DotRecast.Core;
using DotRecast.Core.Numerics;
using DotRecast.Detour;
using DotRecast.Detour.Io;
using XEngine.Vector;

namespace ET
{
    [EntitySystemOf(typeof(PathfindingComponent))]
    public static partial class PathfindingComponentSystem
    {
        [EntitySystem]
        private static void Awake(this PathfindingComponent self, string name)
        {
            self.Name = name;
            self.navMesh = NavmeshComponent.Instance.Get(name);
            
            if (self.navMesh == null)
            {
                throw new Exception($"nav load fail: {name}");
            }
            
            self.filter = new DtQueryDefaultFilter();
            self.query = new DtNavMeshQuery(self.navMesh);
        }

        [EntitySystem]
        private static void Destroy(this PathfindingComponent self)
        {
            self.Name = string.Empty;
            self.navMesh = null;
        }
        
        public static void Find(this PathfindingComponent self, Float3 start, Float3 target, List<Float3> result)
        {
            if (self.navMesh == null)
            {
                Log.Debug("寻路| Find 失败 pathfinding ptr is zero");
                throw new Exception($"pathfinding ptr is zero: {self.Scene().Name}");
            }

            RcVec3f startPos = new(-start.X, start.Y, start.Z);
            RcVec3f endPos = new(-target.X, target.Y, target.Z);

            long startRef;
            long endRef;
            RcVec3f startPt;
            RcVec3f endPt;
            
            self.query.FindNearestPoly(startPos, self.extents, self.filter, out startRef, out startPt, out _);
            self.query.FindNearestPoly(endPos, self.extents, self.filter, out endRef, out endPt, out _);
            
            self.query.FindPath(startRef, endRef, startPt, endPt, self.filter, self.polys, out int polyCount, PathfindingComponent.MAX_POLYS);

            if (polyCount <= 0)
            {
                return;
            }
            
            // In case of partial path, make sure the end point is clamped to the last polygon.
            RcVec3f epos = new(endPt.X, endPt.Y, endPt.Z);
            if (self.polys[polyCount - 1] != endRef)
            {
                DtStatus dtStatus = self.query.ClosestPointOnPoly(self.polys[polyCount - 1], endPt, out RcVec3f closest, out bool _);
                if (dtStatus.Succeeded())
                {
                    epos = closest;
                }
            }

            self.query.FindStraightPath(startPt, epos, self.polys, polyCount, self.straightPath, out int straightCount, PathfindingComponent.MAX_POLYS, DtStraightPathOptions.DT_STRAIGHTPATH_ALL_CROSSINGS);

            for (int i = 0; i < straightCount; ++i)
            {
                RcVec3f pos = self.straightPath[i].pos;
                result.Add(new Float3(-pos.X, pos.Y, pos.Z));
            }
        }
        
        public static Float3 FindRandomPointAroundCircle(this PathfindingComponent self, Float3 center, float radius)
        {
            if (self.navMesh == null)
            {
                throw new Exception($"pathfinding ptr is zero: {self.Scene().Name}");
            }

            RcVec3f centerPos = new(-center.X, center.Y, center.Z);
            
            self.query.FindNearestPoly(centerPos, self.extents, self.filter, out long startRef, out RcVec3f startPos, out _);
            
            DtStatus dtStatus = self.query.FindRandomPointAroundCircle(startRef, startPos, radius, self.filter, self.NavmeshRandom, out _, out RcVec3f endPt);
            if (!dtStatus.Succeeded())
            {
                //throw new Exception($"FindRandomPointAroundCircle error: {self.Scene().Name} {dtStatus.Value}");
                startPos = centerPos;
            }

            return new Float3(-endPt.X, endPt.Y, endPt.Z);
        }
        
        public static Float3 FindRandomPointWithRaduis(this PathfindingComponent self, Float3 pos, float minRadius, float maxRadius)
        {
            if (self.navMesh == null)
            {
                throw new Exception($"pathfinding ptr is zero: {self.Scene().Name}");
            }
            
            int degrees = RandomGenerator.RandomNumber(0, 360);
            float r = RandomGenerator.RandomNumber((int) (minRadius * 1000), (int) (maxRadius * 1000)) / 1000f;

            float x = r * Maths.Cos(Maths.Radians(degrees));
            float z = r * Maths.Sin(Maths.Radians(degrees));

            Float3 findpos = new(pos.X + x, pos.Y, pos.Z + z);

            return self.RecastFindNearestPoint(findpos);
        }

        public static Float3 RecastFindNearestPoint(this PathfindingComponent self, Float3 pos)
        {
            if (self.navMesh == null)
            {
                throw new Exception($"pathfinding ptr is zero: {self.Scene().Name}");
            }

            RcVec3f startPos = new(-pos.X, pos.Y, pos.Z);
            self.query.FindNearestPoly(startPos, self.extents, self.filter, out long startRef, out RcVec3f startPt, out _);
            
            return new Float3(-startPt.X, startPt.Y, startPt.Z);
        }
    }
}