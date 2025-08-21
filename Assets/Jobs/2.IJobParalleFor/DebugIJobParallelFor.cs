using System;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Jobs
{
    public class DebugIJobParallelFor : MonoBehaviour
    {
        public enum JobType
        {
            Simple,
            TwoJob,
            MulDOOne, //多个依赖一个
            OneDOMul, //一个依赖多个
        }

        public JobType jobType = JobType.Simple;

        private NativeArray<int> m_NumsA;
        private NativeArray<int> m_NumsB;
        private NativeArray<int> m_NumsC;

        public void Start()
        {
            TestProcess();
        }

        private void FillArray()
        {
            m_NumsA = new NativeArray<int>(10, Allocator.TempJob);
            for (int i = 0; i < m_NumsA.Length; i++)
            {
                m_NumsA[i] = i;
            }

            m_NumsB = new NativeArray<int>(2, Allocator.TempJob);
            for (int i = 0; i < m_NumsB.Length; i++)
            {
                m_NumsB[i] = i + 10;
            }

            m_NumsC = new NativeArray<int>(2, Allocator.TempJob);
            for (int i = 0; i < m_NumsC.Length; i++)
            {
                m_NumsC[i] = i + 20;
            }
        }

        private void DisposeArray()
        {
            if (m_NumsA.IsCreated)
            {
                //如果 NativeArray 是用 Allocator.TempJob 分配的，必须在同一帧内调用 Dispose()，否则会报错
                m_NumsA.Dispose();
            }

            if (m_NumsB.IsCreated)
            {
                //如果 NativeArray 是用 Allocator.TempJob 分配的，必须在同一帧内调用 Dispose()，否则会报错
                m_NumsB.Dispose();
            }

            if (m_NumsC.IsCreated)
            {
                //如果 NativeArray 是用 Allocator.TempJob 分配的，必须在同一帧内调用 Dispose()，否则会报错
                m_NumsC.Dispose();
            }
        }

        private void DebugNums()
        {
            if (m_NumsA.IsCreated)
            {
                // 必须调用 Complete() 才能安全访问 NativeArray
                for (int i = 0; i < m_NumsA.Length; i++)
                {
                    Debug.Log(m_NumsA[i]);
                }
            }
        }

        private void TestProcess()
        {
            FillArray();
            //==============================================
            //调用Job
            var _ = jobType switch
            {
                JobType.Simple => SimpleJob(),
                _ => throw new ArgumentOutOfRangeException(),
            };

            //==============================================
            DebugNums();
            DisposeArray();
        }

        private bool SimpleJob()
        {
            var jobA = new SquaresJobParallel() { Nums = m_NumsA };
            var handleA = jobA.Schedule(m_NumsA.Length, 2);//第一个参数为数组长度，第二个参数为批处理的数量
            handleA.Complete();
            return true;
        }
    }
}