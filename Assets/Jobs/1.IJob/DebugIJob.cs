using System;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Jobs
{
    public class DebugIJob : MonoBehaviour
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
                JobType.TwoJob => TwoJob(),
                JobType.MulDOOne => MultipleDependentOnOneJob(),
                JobType.OneDOMul => OneDependentOnMultipleJob(),
                _ => throw new ArgumentOutOfRangeException(),
            };

            //==============================================
            DebugNums();
            DisposeArray();
        }

        private bool SimpleJob()
        {
            //创建一个Job 实例
            var job = new SquaresJob() { Nums = m_NumsA };
            //将 Job 提交到 Unity Job System 的工作队列中，让它在后台线程上异步执行
            var jobHandle = job.Schedule();
            //阻塞主线程，直到 Job 执行完毕
            jobHandle.Complete();
            return true;
        }

        private bool TwoJob()
        {
            var jobA = new SquaresJob() { Nums = m_NumsA };
            var jobB = new SquaresJob() { Nums = m_NumsA };

            var handleA = jobA.Schedule();
            //此时直接调用jobB.Schedule()会出现安全检查异常，两个Job都在访问NativeArray<int>
            //导致竞争状态出现--即A还在计算，B就开始访问
            //var handleB = jobB.Schedule();

            //1.可以A的Complete(),在调用B的Schedule()
            // handleA.Complete();
            // var handleB = jobB.Schedule();
            // handleB.Complete();

            //2.本质上B是依赖A的计算结果再计算的，即让B依赖A
            var handleB = jobB.Schedule(handleA);
            handleA.Complete(); //此处其实可以省略，因为只有一个B依赖A，直接等待B的完成即可
            handleB.Complete();
            return true;
        }

        private bool SequenceJob()
        {
            var jobA = new SquaresJob() { Nums = m_NumsA };
            var jobB = new SquaresJob() { Nums = m_NumsA };
            var jobC = new SquaresJob() { Nums = m_NumsA };

            var handleA = jobA.Schedule();
            var handleB = jobB.Schedule(handleA);
            var handleC = jobC.Schedule(handleB);

            handleC.Complete();
            return true;
        }

        private bool MultipleDependentOnOneJob()
        {
            var jobA = new SquaresJob() { Nums = m_NumsA };
            var jobB = new SquaresJob() { Nums = m_NumsB };
            var jobC = new SquaresJob() { Nums = m_NumsC };

            //B和C 依赖A

            var handleA = jobA.Schedule();
            var handleB = jobB.Schedule(handleA);
            var handleC = jobC.Schedule(handleA);

            // 等待所有 Job 完成（包括依赖链）
            JobHandle.CombineDependencies(handleB, handleC).Complete();
            // 或者直接：
            // handleB.Complete(); // 由于 handleB 依赖 handleA，这会自动等待 handleA
            // handleC.Complete(); // 同理


            return true;
        }


        private bool OneDependentOnMultipleJob()
        {
            var jobA = new SquaresJob() { Nums = m_NumsA };
            var jobB = new SquaresJob() { Nums = m_NumsB };
            var jobC = new SquaresJob() { Nums = m_NumsC };

            //A 依赖 B和C
            var handleB = jobB.Schedule();
            var handleC = jobC.Schedule();
            var combineHandle = JobHandle.CombineDependencies(handleB, handleC);
            var handleA = jobA.Schedule(combineHandle);
            handleA.Complete();
            return true;
        }
    }
}