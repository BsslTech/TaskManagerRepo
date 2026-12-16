using Microsoft.EntityFrameworkCore;
using TaskManagement;
using TaskManagement.Models;
using static BSSLTaskManagement.ViewModels.SystemViewModels;

#nullable disable
namespace BSSLTaskManagement.ServicesInterfaces
{
    public interface ISystemSerivces
    {
        Task<List<GeneralCodesVM>> GetGeneralCodesAsync(string code);
        Task<List<SystemTypeVM>> GetSystemTypesAsync();
        Task<ResponseVM> SaveSystemTypesAsync(List<SystemTypeVM> systemTypes);
        Task<List<ModuleDetailsVM>> GetModulesAsync();
        Task<List<ModuleDetailsVM>> GetModulesTypeSystemAsync(int? systemId);
        Task<ResponseVM> SaveModuleSetupAsync(ModuleSetupVM module);

        Task<List<GeneralCodesVM>> GetSystemMenusAsync();
        Task<ResponseVM> SaveSystemMenusAsync(GeneralCodesVM menu);
        Task<List<GeneralCodesVM>> GetClientsAsync();
        Task<ResponseVM> SaveClientAsync(GeneralCodesVM menu);
        Task<TwoFactorVM> GetTwoFactorAuthenticationAsync();
        Task<ResponseVM> SaveTwoFactorAuthenticationAsync(TwoFactorVM twoFactor);
        Task<List<GeneralCodesVM>> GetSystemSubMenusByMenuIdAsync(int menuId);
        Task<ResponseVM> SaveSystemSubMenusByAsync(int menuId, List<GeneralCodesVM> subMenus);
        Task<List<SystemDropDownVM>> GetSystemDropDownValuesByMenuIdAsync(int menuId, int submenuId);
        Task<ResponseVM> SaveSystemDropDownValuesByMenuIdAsync(
            int menuId,
            int subMenuId,
            List<SystemDropDownVM> systemDropdownSubMenu);
    }
    public class SystemSerivces(TaskDbContext context, IWebHostEnvironment environment) : ISystemSerivces
    {
        private readonly TaskDbContext _context = context;
        private readonly IWebHostEnvironment _environment = environment;

        public async Task<List<GeneralCodesVM>> GetGeneralCodesAsync(string code)
        {
            List<GeneralCodesVM> codes = [];
            try
            {
                string type = code.ToUpper();
                if (type == "SYSTEM TYPES")
                {
                    var systemTypes = await GetSystemTypesAsync();
                    if (systemTypes.Count > 0)
                    {
                        codes = [.. systemTypes.Select(i => new GeneralCodesVM { Id = i.SystemId, Description = i.SystemDescription })];
                    }
                }
                else if (type == "MODULES")
                {
                    var moduleTypes = await GetModulesAsync();
                    if (moduleTypes.Count > 0)
                    {
                        codes = [.. moduleTypes.Select(i => new GeneralCodesVM { Id = i.ModuleId, Description = i.ModuleDescription })];
                    }
                }
            }
            catch (Exception ex)
            {
                _ = ex;
                codes = [];
            }
            return codes;
        }
        public async Task<List<SystemTypeVM>> GetSystemTypesAsync()
        {
            List<SystemTypeVM> systemTypes = [];
            try
            {
                systemTypes = await _context.SystemTypeTab.AsNoTracking()
                    .Select(i => new SystemTypeVM
                    {
                        SystemId = i.Id,
                        Code = i.SystemType,
                        SystemCode = i.SystemType,
                        SystemDescription = i.Description,
                        HelperFileName = i.SystemTypeFileName,
                        HelperFile = null,
                    }).ToListAsync();
            }
            catch (Exception ex)
            {
                _ = ex;
                systemTypes = [];
            }
            return systemTypes;
        }
        public async Task<ResponseVM> SaveSystemTypesAsync(List<SystemTypeVM> systemTypes)
        {
            if (systemTypes == null || systemTypes.Count == 0)
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription = "System types missing"
                };

            string folderPath = Path.Combine(_environment.WebRootPath, "HelpFile");

            try
            {
                // Ensure folder exists
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var dbTypes = await _context.SystemTypeTab.ToListAsync();

                var dbDict = dbTypes
                    .ToDictionary(x => x.SystemType, StringComparer.OrdinalIgnoreCase);

                var incomingDict = systemTypes
                    .ToDictionary(x => x.Code, StringComparer.OrdinalIgnoreCase);

                foreach (var item in systemTypes)
                {
                    string fileName = item.HelperFileName;
                    string filePath = string.IsNullOrWhiteSpace(fileName) ? "" : Path.Combine(folderPath, fileName);

                    // Handle file upload
                    if (item.HelperFile != null && item.HelperFile.Length > 0)
                    {
                        var extension = Path.GetExtension(item.HelperFile.FileName).ToLower();

                        var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };

                        if (!allowedExtensions.Contains(extension))
                        {
                            return new ResponseVM
                            {
                                Status = "Error",
                                StatusDescription = $"Invalid file type for {item.SystemCode}"
                            };
                        }

                        using var stream = new FileStream(filePath, FileMode.Create);
                        await item.HelperFile.CopyToAsync(stream);
                    }

                    if (dbDict.TryGetValue(item.Code, out var existing))
                    {
                        existing.SystemType = item.SystemCode;
                        existing.Description = item.SystemDescription;
                        existing.SystemTypeFileName = fileName;
                        existing.FolderPath = filePath;
                    }
                    else
                    {
                        var newItem = new SystemTypeTab
                        {
                            SystemType = item.SystemCode,
                            Description = item.SystemDescription,
                            SystemTypeFileName = fileName ?? "",
                            FolderPath = !string.IsNullOrWhiteSpace(fileName) ? filePath : ""
                        };

                        _context.SystemTypeTab.Add(newItem);
                    }
                }

                // DELETE records not in incoming list
                var toDelete = dbTypes
                    .Where(x => !incomingDict.ContainsKey(x.SystemType))
                    .ToList();

                foreach (var item in toDelete)
                {
                    var oldFile = Path.Combine(folderPath, item.SystemTypeFileName ?? "");

                    if (File.Exists(oldFile))
                        File.Delete(oldFile);
                }

                if (toDelete.Any())
                    _context.SystemTypeTab.RemoveRange(toDelete);

                await _context.SaveChangesAsync();

                return new ResponseVM
                {
                    Status = "Success",
                    StatusDescription = "System types successfully saved"
                };
            }
            catch (Exception ex)
            {
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription = $"System types not successfully saved: {ex.Message}"
                };
            }
        }
        public async Task<List<ModuleDetailsVM>> GetModulesAsync()
        {
            List<ModuleDetailsVM> moduleList = [];
            try
            {
                moduleList = await _context.ModuleSetup.AsNoTracking()
                    .Select(i => new ModuleDetailsVM
                    {
                        SystemId = i.SystemTypeTabId,
                        SystemCode = i.SystemTypeTab.SystemType,
                        SystemDescription = i.SystemTypeTab.Description,
                        ModuleId = i.Id,
                        ModuleCode = i.ModuleCode,
                        Code = i.ModuleCode,
                        ModuleDescription = i.Description,
                        HelperFileName = i.ModuleFileName,
                        HelperFile = null,
                        YouTubeHash = i.VideoUrl
                    }).ToListAsync();
            }
            catch (Exception ex)
            {
                _ = ex;
                moduleList = [];
            }
            return moduleList;
        }
        public async Task<List<ModuleDetailsVM>> GetModulesTypeSystemAsync(int? systemId)
        {
            List<ModuleDetailsVM> moduleList = [];
            try
            {
                moduleList = await _context.ModuleSetup.AsNoTracking().Where(i => i.SystemTypeTabId == systemId)
                    .Select(i => new ModuleDetailsVM
                    {
                        SystemId = i.SystemTypeTabId,
                        SystemCode = i.SystemTypeTab.SystemType,
                        SystemDescription = i.SystemTypeTab.Description,
                        ModuleId = i.Id,
                        ModuleCode = i.ModuleCode,
                        Code = i.ModuleCode,
                        ModuleDescription = i.Description,
                        HelperFileName = i.ModuleFileName,
                        HelperFile = null,
                        YouTubeHash = i.VideoUrl
                    }).OrderBy(i => i.ModuleCode).ToListAsync();
            }
            catch (Exception ex)
            {
                _ = ex;
                moduleList = [];
            }
            return moduleList;
        }

        public async Task<ResponseVM> SaveModuleSetupAsync(ModuleSetupVM module)
        {
            var type = new SystemTypeVM();
            if (module.SystemId == null)
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription = "Select system type"
                };
            var systemTypes = await GetSystemTypesAsync();
            if (systemTypes.Count > 0)
            {
                type = systemTypes.FirstOrDefault(k => k.SystemId == module.SystemId);
                if (type == null)
                    return new ResponseVM
                    {
                        Status = "Error",
                        StatusDescription = "System type code not found"
                    };
            }
            else
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription = "System types not found"
                };

            if (module.ModuleDetails == null || module.ModuleDetails.Count == 0)
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription = "Module types missing"
                };

            string folderPath = Path.Combine(_environment.WebRootPath, "HelpFile");

            try
            {
                // Ensure folder exists
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var dbModules = await _context.ModuleSetup.Where(x => x.SystemTypeTabId == module.SystemId).ToListAsync();

                var dbDict = dbModules
                    .ToDictionary(x => x.ModuleCode, StringComparer.OrdinalIgnoreCase);

                var incomingDict = module.ModuleDetails
                    .ToDictionary(x => x.ModuleCode, StringComparer.OrdinalIgnoreCase);

                foreach (var item in module.ModuleDetails)
                {
                    string newFileName = null;
                    string newFilePath = null;

                    // Handle file upload
                    if (item.HelperFile != null && item.HelperFile.Length > 0)
                    {
                        var extension = Path.GetExtension(item.HelperFile.FileName).ToLower();

                        var allowedExtensions = new[] { ".pdf", ".doc", ".docx" };

                        if (!allowedExtensions.Contains(extension))
                        {
                            return new ResponseVM
                            {
                                Status = "Error",
                                StatusDescription = $"Invalid file type for {item.SystemCode}"
                            };
                        }

                        newFileName = $"{type.SystemCode}{item.ModuleCode}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
                        newFilePath = Path.Combine(folderPath, newFileName);

                        using var stream = new FileStream(newFilePath, FileMode.Create);
                        await item.HelperFile.CopyToAsync(stream);
                    }

                    if (dbDict.TryGetValue(item.ModuleCode, out var existing))
                    {
                        // Delete old file if new file uploaded
                        if (!string.IsNullOrEmpty(newFileName))
                        {
                            var oldFile = Path.Combine(folderPath, existing.ModuleFileName ?? "");

                            if (File.Exists(oldFile))
                                File.Delete(oldFile);

                            existing.ModuleFileName = newFileName;
                            existing.FolderPath = newFilePath;
                        }
                        existing.SystemTypeTabId = (int)module.SystemId;
                        existing.SystemType = type.SystemCode;
                        existing.ModuleCode = item.ModuleCode;
                        existing.Description = item.ModuleDescription;
                        existing.VideoUrl = item.YouTubeHash ?? "";
                    }
                    else
                    {
                        var newItem = new ModuleSetup
                        {
                            SystemType = type.SystemCode,
                            SystemTypeTabId = (int)module.SystemId,

                            ModuleCode = item.ModuleCode,
                            Description = item.ModuleDescription,
                            ModuleFileName = newFileName ?? "",
                            FolderPath = newFilePath ?? "",
                            VideoUrl = item.YouTubeHash ?? "",
                        };

                        _context.ModuleSetup.Add(newItem);
                    }
                }

                // DELETE records not in incoming list
                var toDelete = dbModules
                    .Where(x => !incomingDict.ContainsKey(x.ModuleCode))
                    .ToList();

                foreach (var item in toDelete)
                {
                    var oldFile = Path.Combine(folderPath, item.ModuleFileName ?? "");

                    if (File.Exists(oldFile))
                        File.Delete(oldFile);
                }

                if (toDelete.Any())
                    _context.ModuleSetup.RemoveRange(toDelete);

                await _context.SaveChangesAsync();

                return new ResponseVM
                {
                    Status = "Success",
                    StatusDescription = "System type modules successfully saved"
                };
            }
            catch (Exception ex)
            {
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription = $"System type module not successfully saved: {ex.Message}"
                };
            }
        }

        public async Task<List<GeneralCodesVM>> GetSystemMenusAsync()
        {
            List<GeneralCodesVM> generalCodes = [];
            try
            {
                generalCodes = await _context.SystemMenuTab.AsNoTracking()
                    .Select(i => new GeneralCodesVM
                    {
                        Id = i.Id,
                        Code = i.Code,
                        Description = i.Desc,
                    }).ToListAsync();
            }
            catch (Exception ex)
            {
                _ = ex;
                generalCodes = [];
            }
            return generalCodes;
        }

        public async Task<ResponseVM> SaveSystemMenusAsync(GeneralCodesVM menu)
        {
            if (string.IsNullOrWhiteSpace(menu.Code))
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription = "Enter menu code"
                };
            if (string.IsNullOrWhiteSpace(menu.Description))
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription = "Enter menu description"
                };
            try
            {

                var dbModule = await _context.SystemMenuTab.Where(x => x.Id == menu.Id).FirstOrDefaultAsync() ?? new SystemMenuTab();
                dbModule.Code = menu.Code;
                dbModule.Desc = menu.Description;

                if (menu.Id == null)
                    _context.SystemMenuTab.Add(dbModule);
                else
                    _context.SystemMenuTab.Update(dbModule);
                int succeeded = await _context.SaveChangesAsync();

                return new ResponseVM
                {
                    Status = succeeded > 0 ? "Success" : "Failed",
                    StatusDescription = succeeded > 0 ? "System menu successfully saved" : "System menu not successfully saved"
                };
            }
            catch (Exception ex)
            {
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription = $"System menu not successfully saved: {ex.Message}"
                };
            }
        }

        public async Task<List<GeneralCodesVM>> GetClientsAsync()
        {
            List<GeneralCodesVM> generalCodes = [];
            try
            {
                generalCodes = await _context.ClientTab.AsNoTracking()
                    .Select(i => new GeneralCodesVM
                    {
                        Id = i.Id,
                        Code = i.ClientCode,
                        Description = i.ClientName,
                    }).ToListAsync();
            }
            catch (Exception ex)
            {
                _ = ex;
                generalCodes = [];
            }
            return generalCodes;
        }

        public async Task<ResponseVM> SaveClientAsync(GeneralCodesVM menu)
        {
            if (string.IsNullOrWhiteSpace(menu.Code))
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription = "Enter client code"
                };
            if (string.IsNullOrWhiteSpace(menu.Description))
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription = "Enter client name"
                };

            try
            {

                var dbModule = await _context.ClientTab.Where(x => x.Id == menu.Id).FirstOrDefaultAsync() ?? new ClientTab();
                dbModule.ClientCode = menu.Code;
                dbModule.ClientName = menu.Description;

                if (menu.Id == null)
                    _context.ClientTab.Add(dbModule);
                else
                    _context.ClientTab.Update(dbModule);

                int succeeded = await _context.SaveChangesAsync();

                return new ResponseVM
                {
                    Status = succeeded > 0 ? "Success" : "Failed",
                    StatusDescription = succeeded > 0 ? "Client name successfully saved" : "Client name not successfully saved"
                };
            }
            catch (Exception ex)
            {
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription = $"Client name not successfully saved: {ex.Message}"
                };
            }
        }

        public async Task<TwoFactorVM> GetTwoFactorAuthenticationAsync()
        {
            try
            {
                var records = await _context.TwoFactorTab
                    .AsNoTracking()
                    .ToListAsync();

                if (records.Count == 0)
                    return new TwoFactorVM();

                var first = records.First();

                return new TwoFactorVM
                {
                    UseType = first.UseType,
                    MaxNumber = first.MaxNumber,
                    Seconds = first.Seconds,

                    TwoFactorDetails = [.. records
                        .Select(tf => new TwoFactorSetupVM
                        {
                            Code = tf.Code,
                            Description = tf.Description
                        })]
                };
            }
            catch (Exception ex)
            {
                // _logger.LogError(
                //     ex,
                //     "Error retrieving two-factor authentication settings.");

                return new TwoFactorVM();
            }
        }

        public async Task<ResponseVM> SaveTwoFactorAuthenticationAsync(TwoFactorVM twoFactor)
        {
            if (twoFactor == null)
            {
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription =
                        "Two-factor authentication data is missing."
                };
            }
            if (twoFactor.UseType == "")
            {
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription =
                        "Select use type."
                };
            }
            if (twoFactor.MaxNumber == null || twoFactor.MaxNumber == 0)
            {
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription =
                        "Enter max number."
                };
            }
            if (twoFactor.TwoFactorDetails == null ||
                !twoFactor.TwoFactorDetails.Any())
            {
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription =
                        "At least one two-factor authentication method is required."
                };
            }

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync();

                // Remove existing records
                var existingRecords =
                    await _context.TwoFactorTab.ToListAsync();

                if (existingRecords.Any())
                {
                    _context.TwoFactorTab.RemoveRange(existingRecords);
                }

                // Add new records
                var newRecords = twoFactor.TwoFactorDetails
                    .Select(tf => new TwoFactorTab
                    {
                        UseType = twoFactor.UseType,
                        MaxNumber = twoFactor.MaxNumber,
                        Seconds = twoFactor.Seconds,
                        Code = tf.Code,
                        Description = tf.Description
                    })
                    .ToList();

                _context.TwoFactorTab.AddRange(newRecords);

                var succeeded =
                    await _context.SaveChangesAsync();

                if (succeeded <= 0)
                {
                    await transaction.RollbackAsync();

                    return new ResponseVM
                    {
                        Status = "Failed",
                        StatusDescription =
                            "Two-factor authentication settings were not saved."
                    };
                }

                await transaction.CommitAsync();

                return new ResponseVM
                {
                    Status = "Success",
                    StatusDescription =
                        "Two-factor authentication settings successfully saved."
                };
            }
            catch (Exception ex)
            {
                // Log ex here
                // _logger.LogError(
                //     ex,
                //     "Error saving two-factor authentication settings.");

                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription =
                        "An error occurred while saving the two-factor authentication settings."
                };
            }
        }

        public async Task<List<GeneralCodesVM>> GetSystemSubMenusByMenuIdAsync(int menuId)
        {
            List<GeneralCodesVM> generalCodes = [];
            try
            {
                generalCodes = await _context.SystemSubMenuTab.Where(s => s.SystemMenuTabId == menuId).AsNoTracking()
                    .Select(i => new GeneralCodesVM
                    {
                        Id = i.Id,
                        Code = i.Code,
                        Description = i.Desc,
                    }).ToListAsync();
            }
            catch (Exception ex)
            {
                _ = ex;
                generalCodes = [];
            }
            return generalCodes;
        }

        public async Task<ResponseVM> SaveSystemSubMenusByAsync(int menuId, List<GeneralCodesVM> subMenus)
        {
            var response = new ResponseVM
            {
                Status = "Error",
                StatusDescription = "Sub-Menus could not be saved or updated"
            };

            var submenusToSave = subMenus.Where(s => !string.IsNullOrWhiteSpace(s.Code)
            && !string.IsNullOrWhiteSpace(s.Description)).ToList();
            if (!submenusToSave.Any())
            {
                response.StatusDescription = "At least one sub-menu is required";
                return response;

            }

            try
            {

                var dbSubmenus = await context.SystemSubMenuTab.Where(k => k.SystemMenuTabId == menuId).ToListAsync();

                var dbDict = dbSubmenus
                .ToDictionary(x => x.Code, StringComparer.OrdinalIgnoreCase);
                // .ToDictionary(x => x.Id);

                var incomingDict = submenusToSave.ToDictionary(x => x.Code, StringComparer.OrdinalIgnoreCase);

                foreach (var item in submenusToSave)
                {
                    // if (item.Id.HasValue && dbDict.TryGetValue(item.Id.Value, out var existing))
                    if (dbDict.TryGetValue(item.Code, out var existing))
                    {
                        existing.Desc = item.Description;
                        existing.Code = item.Code;
                        existing.SystemMenuTabId = menuId;
                    }
                    else
                    {
                        var newItem = new SystemSubMenuTab
                        {
                            Code = item.Code,
                            Desc = item.Description,
                            SystemMenuTabId = menuId,
                        };

                        context.SystemSubMenuTab.Add(newItem);
                    }
                }

                // DELETE records not in incoming list
                var toDelete = dbSubmenus
                    .Where(x => !incomingDict.ContainsKey(x.Code))
                    .ToList();

                // if (toDelete.Any())
                //     context.SystemSubMenuTab.RemoveRange(toDelete);

                // Preferred over the commented code above because it checks whether
                // each record is referenced in SystemDefTab before deleting it.
                // helps prevent foreign key constraint violations.
                foreach (var item in toDelete)
                {
                    bool isReferenced = await context.SystemDefTab
                        .AnyAsync(x => x.SystemSubMenuTabId == item.Id);

                    if (!isReferenced)
                    {
                        context.SystemSubMenuTab.Remove(item);
                    }
                }

                await context.SaveChangesAsync();

                return new ResponseVM
                {
                    Status = "Success",
                    StatusDescription = "Sub-menu successfully saved"
                };
            }
            catch (Exception ex)
            {
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription = $"Sub-menu not successfully saved: {ex.Message}"
                };
            }
        }
        public async Task<List<SystemDropDownVM>> GetSystemDropDownValuesByMenuIdAsync(int menuId, int submenuId)
        {
            List<SystemDropDownVM> generalCodes = [];
            try
            {
                generalCodes = await _context.SystemDefTab.Where(s => s.SystemSubMenuTabId == submenuId
                && s.SystemSubMenuTab.SystemMenuTab.Id == menuId).AsNoTracking()
                    .Select(i => new SystemDropDownVM
                    {
                        Code = i.Code,
                        SystemDescription = i.Desc,
                        // Description = i.Description ?? "",
                        RelatedTo = i.IsLiquid,
                        OrderNumber = i.OrderNo
                    }).ToListAsync();
            }
            catch (Exception ex)
            {
                _ = ex;
                generalCodes = [];
            }
            return generalCodes;
        }

        public async Task<ResponseVM> SaveSystemDropDownValuesByMenuIdAsync(
            int menuId,
            int subMenuId,
            List<SystemDropDownVM> systemDropdownSubMenu)
        {
            var response = new ResponseVM
            {
                Status = "Error",
                StatusDescription = "Dropdown values could not be saved or updated"
            };

            if (systemDropdownSubMenu == null || systemDropdownSubMenu.Count == 0)
            {
                response.StatusDescription = "There are no dropdown records to save.";
                return response;
            }

            var dropdownsToSave = systemDropdownSubMenu.Where(s => !string.IsNullOrWhiteSpace(s.Code)
            && !string.IsNullOrWhiteSpace(s.SystemDescription)).ToList();
            if (!dropdownsToSave.Any())
            {
                response.StatusDescription = "At least one dropdown value is required";
                return response;
            }

            // Check for duplicate codes within the submitted records.
            var duplicateCodes = systemDropdownSubMenu
                .Where(x => !string.IsNullOrWhiteSpace(x.Code))
                .GroupBy(x => x.Code.Trim(), StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            if (duplicateCodes.Count > 0)
            {
                response.StatusDescription = $"Duplicate dropdown code(s): {string.Join(", ", duplicateCodes)}";
                return response;
            }

            try
            {
                var dbDropdowns = await context.SystemDefTab.Where(k => k.SystemSubMenuTabId == subMenuId).ToListAsync();

                var dbDict = dbDropdowns
                    .ToDictionary(x => x.Code.Trim(), StringComparer.OrdinalIgnoreCase);

                var incomingDict = dropdownsToSave.ToDictionary(x => x.Code.Trim(), StringComparer.OrdinalIgnoreCase);

                foreach (var item in dropdownsToSave)
                {
                    if (dbDict.TryGetValue(item.Code.Trim(), out var existing))
                    {
                        existing.Desc = item.SystemDescription;
                        existing.Code = item.Code;
                        existing.OrderNo = item.OrderNumber ?? 0;
                        existing.IsLiquid = item.RelatedTo;
                        existing.Description = item.Description ?? "";
                    }
                    else
                    {
                        var newItem = new SystemDefTab
                        {
                            Code = item.Code,
                            Desc = item.SystemDescription,
                            OrderNo = item.OrderNumber ?? 0,
                            IsLiquid = item.RelatedTo,
                            Description = item.Description ?? "",
                            SystemSubMenuTabId = subMenuId,
                        };

                        context.SystemDefTab.Add(newItem);
                    }
                }

                // DELETE records not in incoming list
                var toDelete = dbDropdowns
                    .Where(x => !incomingDict.ContainsKey(x.Code))
                    .ToList();

                if (toDelete.Any())
                    context.SystemDefTab.RemoveRange(toDelete);

                await context.SaveChangesAsync();

                return new ResponseVM
                {
                    Status = "Success",
                    StatusDescription = "Dropdown values successfully saved"
                };
            }
            catch (Exception ex)
            {
                return new ResponseVM
                {
                    Status = "Error",
                    StatusDescription = $"Dropdown values not successfully saved: {ex.Message}"
                };
            }
        }
    }
}
