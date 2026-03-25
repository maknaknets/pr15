using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Windows.Media;
using WpfApp3;

namespace WpfApp3
{
    public static class CompatibilityHelper
    {
        public class CompatibilityResult
        {
            public bool IsCompatible { get; set; }
            public List<string> Errors { get; set; }

            public CompatibilityResult()
            {
                Errors = new List<string>();
            }
        }

        public static CompatibilityResult CheckAssembly(List<basepart_> selectedParts)
        {
            var result = new CompatibilityResult();

            basepart_ cpuPart = selectedParts.FirstOrDefault(p => p.parttypeid == 1);
            basepart_ gpuPart = selectedParts.FirstOrDefault(p => p.parttypeid == 2);
            basepart_ ramPart = selectedParts.FirstOrDefault(p => p.parttypeid == 3);
            basepart_ motherboardPart = selectedParts.FirstOrDefault(p => p.parttypeid == 4);
            basepart_ casePart = selectedParts.FirstOrDefault(p => p.parttypeid == 5);
            basepart_ psuPart = selectedParts.FirstOrDefault(p => p.parttypeid == 6);
            basepart_ coolerPart = selectedParts.FirstOrDefault(p => p.parttypeid == 7);

            cpu_ cpu = cpuPart != null ? cpuPart.cpu_ : null;
            gpu_ gpu = gpuPart != null ? gpuPart.gpu_ : null;
            ram_ ram = ramPart != null ? ramPart.ram_ : null;
            motherboard_ motherboard = motherboardPart != null ? motherboardPart.motherboard_ : null;
            case_ caseItem = casePart != null ? casePart.case_ : null;
            powersupply_ psu = psuPart != null ? psuPart.powersupply_ : null;
            processorcooler_ cooler = coolerPart != null ? coolerPart.processorcooler_ : null;

            // 1. Сокет: CPU ↔ Motherboard
            if (cpu != null && motherboard != null)
            {
                if (cpu.socketid != motherboard.socketid)
                {
                    socket_ cpuSocket = cpu.socket_;
                    socket_ moboSocket = motherboard.socket_;
                    string cpuSocketName = cpuSocket != null ? cpuSocket.name : "Unknown";
                    string moboSocketName = moboSocket != null ? moboSocket.name : "Unknown";
                    result.Errors.Add(string.Format("❌ Процессор (сокет {0}) не совместим с материнской платой ({1})", cpuSocketName, moboSocketName));
                }
            }

            // 2. Сокет: CPU ↔ Cooler (через socketprocessorcooler_)
            if (cpu != null && cooler != null)
            {
                var supportedSockets = cooler.socketprocessorcooler_.ToList();
                bool supportsSocket = supportedSockets.Any(s => s.socketid == cpu.socketid);
                if (!supportsSocket)
                {
                    socket_ cpuSocket = cpu.socket_;
                    string cpuSocketName = cpuSocket != null ? cpuSocket.name : "Unknown";
                    result.Errors.Add(string.Format("❌ Кулер не поддерживает сокет процессора {0}", cpuSocketName));
                }
            }

            // 3. Форм-фактор: Motherboard ↔ Case (через boardformfactorcase_)
            if (motherboard != null && caseItem != null)
            {
                var supportedFF = caseItem.boardformfactorcase_.ToList();
                bool supportsFF = supportedFF.Any(b => b.formfactorid == motherboard.formfactorid);
                if (!supportsFF)
                {
                    formfactor_ ff = motherboard.formfactor_;
                    string ffName = ff != null ? ff.name : "Unknown";
                    result.Errors.Add(string.Format("❌ Материнская плата ({0}) не подходит к корпусу", ffName));
                }
            }

            // 4. Тип памяти: Motherboard ↔ RAM
            if (motherboard != null && ram != null)
            {
                if (motherboard.memorytypeid != ram.memorytypeid)
                {
                    memorytype_ moboMem = motherboard.memorytype_;
                    memorytype_ ramMem = ram.memorytype_;
                    string moboMemName = moboMem != null ? moboMem.name : "Unknown";
                    string ramMemName = ramMem != null ? ramMem.name : "Unknown";
                    result.Errors.Add(string.Format("❌ Тип памяти: плата поддерживает {0}, выбрана {1}", moboMemName, ramMemName));
                }
            }

            // 5. Мощность БП >= рекомендация GPU + 100Вт
            if (gpu != null && psu != null)
            {
                int recommendedPower = (gpu.recommendpower ?? 0) + 100;
                if (psu.power < recommendedPower)
                {
                    result.Errors.Add(string.Format("❌ Блок питания ({0}Вт) слабее рекомендуемого ({1}Вт)", psu.power, recommendedPower));
                }
            }

            result.IsCompatible = result.Errors.Count == 0;
            return result;
        }
    }
}
