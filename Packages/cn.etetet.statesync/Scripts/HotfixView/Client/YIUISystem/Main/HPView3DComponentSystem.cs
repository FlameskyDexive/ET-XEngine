using System;
using XEngine.Runtime;
using YIUIFramework;
using System.Collections.Generic;

namespace ET.Client
{
    /// <summary>
    /// Author  Lsy
    /// Date    2024.12.10
    /// Desc
    /// </summary>
    public static partial class HPView3DComponentSystem
    {
        [EntitySystem]
        private static void YIUIInitialize(this HPView3DComponent self)
        {
            self.m_OwnerUnit = self.Parent.GetParent<Unit>();
        }

        [EntitySystem]
        private static void Destroy(this HPView3DComponent self)
        {
        }

        [EntitySystem]
        private static void LateUpdate(this ET.Client.HPView3DComponent self)
        {
            if (self.Player == null)
            {
                var player = UnitHelper.GetMyUnitFromCurrentScene(self.Scene());
                if (player == null)
                {
                    self.m_Player = default;
                }
                else
                {
                    self.m_Player = player;
                }
            }

            if (self.Player == null)
            {
                self.u_DataShow.SetValue(false);
                return;
            }

            if (Float3.Distance(self.Player.Position, self.OwnerUnit.Position) <= 10)
            {
                self.u_DataShow.SetValue(true);
                self.UIBase.OwnerRectTransform.LocalPosition = self.OwnerUnit.Position;
            }
            else
            {
                self.u_DataShow.SetValue(false);
            }
        }

        #region YIUIEvent开始

        #endregion YIUIEvent结束
    }
}