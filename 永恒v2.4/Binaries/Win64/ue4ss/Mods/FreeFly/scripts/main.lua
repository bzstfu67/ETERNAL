







local CONFIG = {
    FLY_SPEED = 5200.0,       
    BOOST_MULT = 4.0,         
    MOVE_SPEED_MULT = 5.0,    
    BOT_INTERVAL = 3.0,       
    BOT_BATCH = 6,            
    RAD_BOT_BATCH = 2,        
    BOT_RADIUS = 20000.0,     
    FIRE_RATE_MULT = 1.5,     
    JUMP_MAX_COUNT = 5.0,     
    AIM_RANGE = 20000.0,      
    AIM_FOV_DEG = 45.0,       
    AIM_SMOOTH = 12.0,        
    AIM_PART = "HEAD",        
    ESP_MAX_DISTANCE = 30000.0, 
    ESP_BOX = 1,              
    ESP_HP = 1,               
    ESP_DIST = 1,             
    ESP_WARN = 1,             
    GUNSOUL_COUNT = 6,        
    GUNSOUL_RADIUS = 130.0,   
    GUNSOUL_SCALE = 0.5,       
    ROTATE_SPEED = 90.0,      
    KAMUI_SPIN = 1.3,
    KAMUI_SPIN_SPEED = 1100.0,
    DANCE_SPEED = 620.0,
    TICK_MS = 15,
    DEBUG_IPC = true,
}

local TAG = "[MetroPanel]"
local MOD_DIR = "D:/Windows-patched/Windows/MetroScenes/Binaries/Win64/ue4ss/Mods/FreeFly/"
local H = require("UEHelpers")
local PREVIOUS = rawget(_G, "MetroPanel")
local WEAPON_ORIGINAL_RPM = rawget(_G, "MetroWeaponOriginalRPM") or {}
_G.MetroWeaponOriginalRPM = WEAPON_ORIGINAL_RPM
local WEAPON_ORIGINAL_RECOIL = rawget(_G, "MetroWeaponOriginalRecoil") or {}
_G.MetroWeaponOriginalRecoil = WEAPON_ORIGINAL_RECOIL

if PREVIOUS and PREVIOUS.config then
    for k, v in pairs(CONFIG) do
        if type(PREVIOUS.config[k]) == type(v) then CONFIG[k] = PREVIOUS.config[k] end
    end
end

local function previousState(key, default)
    if PREVIOUS and PREVIOUS.state and PREVIOUS.state[key] ~= nil then
        return PREVIOUS.state[key]
    end
    return default
end

local S = {
    on = previousState("on", true),
    applied = false,
    speedOn = previousState("speedOn", false),
    speedApplied = false,
    speedSaved = previousState("speedSaved", nil),
    speedFieldCount = 0,
    botsOn = previousState("botsOn", false),
    radBotsOn = previousState("radBotsOn", false),
    botWait = 0.0,
    radBotWait = 0.0,
    lastBotCount = 0,
    lastBotCandidates = 0,
    lastRadCount = 0,
    fireRateOn = previousState("fireRateOn", false),
    fireCount = 0,
    weaponSaved = {},
    noRecoilOn = previousState("noRecoilOn", false),
    recoilSaved = {},
    recoilCount = 0,
    multiJumpOn = previousState("multiJumpOn", false),
    jumpSaved = previousState("jumpSaved", nil),
    jumpApplied = false,
    aimOn = previousState("aimOn", false),
    aimTarget = nil,
    aimCount = 0,
    aimWarned = false,
    aimTraceWarned = false,
    aimTraceCount = 0,
    aimBlockedCount = 0,
    espOn = previousState("espOn", false),
    espCount = 0,
    espDirty = false,
    aimWarned = false,
    ammoOn = false,
    ammoCount = 0,
    cooldownOn = false,
    cooldownCount = 0,
    gunSoulOn = false,
    kamuiOn = false,
    kamuiSpin = false,
    kamuiPoint = nil,
    kamuiElapsed = 0.0,
    kamuiSpinYaw = 0.0,
    kamuiCount = 0,
    camSpinOn = previousState("camSpinOn", false),
    camSpinYaw = 0.0,
    camSpinCount = 0,
    gunSoulCount = 0,
    gunSoulAngle = 0.0,
    gunSoulRetry = 0,
    gunSoulComps = {},
    gunSoulNames = {},
    espDisplayConfigured = false,
    autoRotateOn = previousState("autoRotateOn", false),
    rotateCount = 0,
    rotYaw = 0.0,
    flyPeekOnly = previousState("flyPeekOnly", false),
    flyActive = false,
    peekOn = previousState("peekOn", false),
    leanCount = 0,
    danceMoveOn = previousState("danceMoveOn", true),
    danceMoveCount = 0,
    danceHold = 0,
    flyVert = 0,
    godOn = false,
    godCount = 0,
    modelApplied = false,
    evaOn = false,
    evaDone = nil,
    evaPick = 0,
    evaCount = 0,
    modelPath = "",
    modelOriginal = nil,
    modelName = "",
    modelCount = 0,
    keyOk = true,
    keyWarned = false,
    keys = {},
    saved = nil,
}

local function log(msg)
    print(TAG .. " " .. tostring(msg) .. "\n")
end

local function panelProcessAlive()
    
    
    local ok, out = pcall(function()
        local p = io.popen('tasklist /FI "IMAGENAME eq MetroPanel.exe" /NH')
        if not p then return nil end
        local text = p:read("*a")
        p:close()
        return text
    end)
    if not ok or not out then return false end
    return string.find(out, "MetroPanel.exe", 1, true) ~= nil
end

local function panelRunning()
    
    local f = io.open(MOD_DIR .. "panel_pid.txt", "r")
    if not f then return panelProcessAlive() end
    local pid = (f:read("*a") or ""):gsub("%s", "")
    f:close()
    if pid == "" then return panelProcessAlive() end
    local ok, listing = pcall(function()
        local p = io.popen('tasklist /FI "PID eq ' .. pid .. '" /NH')
        if not p then return nil end
        local out = p:read("*a")
        p:close()
        return out
    end)
    if not ok or listing == nil then return true end
    if string.find(listing, "MetroPanel.exe", 1, true) then return true end
    os.remove(MOD_DIR .. "panel_pid.txt")
    return panelProcessAlive()
end

local function openUI()
    
        
    local flag = io.open(MOD_DIR .. "ui_show.txt", "w")
    if flag then flag:write(tostring(os.time())); flag:close() end
    if panelRunning() then return end
    os.execute('start "" "D:\\Windows-patched\\Windows\\MetroScenes\\Binaries\\Win64\\ue4ss\\Mods\\FreeFly\\MetroPanel.exe"')
end


local function closeUI()
    local flag = io.open(MOD_DIR .. "ui_hide.txt", "w")
    if flag then flag:write(tostring(os.time())); flag:close() end
end

local function isValid(o)
    if o == nil then return false end
    local ok, v = pcall(function() return o:IsValid() end)
    return ok and v == true
end

local function getPC()
    local ok, pc = pcall(function() return H.GetPlayerController() end)
    if ok and isValid(pc) then return pc end
    return nil
end

local function getPawn(pc)
    if not pc then return nil end
    local ok, pawn = pcall(function() return pc.Pawn end)
    if ok and isValid(pawn) then return pawn end
    return nil
end

local function getCM(pawn)
    if not pawn then return nil end
    local ok, cm = pcall(function() return pawn.CharacterMovement end)
    if ok and isValid(cm) then return cm end
    return nil
end

local function readNumber(obj, key)
    if not obj then return nil end
    local ok, v = pcall(function() return obj[key] end)
    if not ok then return nil end
    if type(v) == "number" then return v end
    return nil
end

local function writeNumber(obj, key, value)
    if not obj or type(value) ~= "number" then return false end
    return pcall(function() obj[key] = value end)
end

local function clamp(v, lo, hi)
    if v < lo then return lo end
    if v > hi then return hi end
    return v
end

local function flySpeed()
    return CONFIG.FLY_SPEED * (S.speedOn and CONFIG.MOVE_SPEED_MULT or 1.0)
end





local rotBuild, rotRelease, installRotHook   

local function toggleAutoRotate(force)
    if force == nil then S.autoRotateOn = not S.autoRotateOn else S.autoRotateOn = (force == true) end
    S.rotateCount = 0
    S.rotYaw = 0.0
    S.rotLast = nil
    
    if S.autoRotateOn then
        S.rotTargets = nil
        S.rotHooked = false
        S.rotTried = false
        local pawn = getPawn(getPC())
        if pawn then
            rotBuild(pawn)
            S.rotStart = os.clock()
            installRotHook()
            log(string.format("AUTO ROTATE ON (pawn yaw) base=%.1f", S.rotBaseYaw or 0.0))
        else
            log("AUTO ROTATE ON (pawn yaw) waiting for pawn")
        end
    else
        rotRelease()
        S.rotHooked = false
        S.rotTried = false
        log("AUTO ROTATE OFF (pawn yaw)")
    end
    return S.autoRotateOn
end

local function toggleFlyPeekOnly(force)
    if force == nil then S.flyPeekOnly = not S.flyPeekOnly else S.flyPeekOnly = (force == true) end
    S.flyActive = false
    log("FLY PEEK ONLY " .. (S.flyPeekOnly and "ON" or "OFF"))
    return S.flyPeekOnly
end

local function togglePeek(force)
    if force == nil then S.peekOn = not S.peekOn else S.peekOn = (force == true) end
    S.leanCount = 0
    log("PEEK " .. (S.peekOn and "ON" or "OFF"))
    return S.peekOn
end

local function suppressLean(pawn)
    if not pawn then return end
    local ok, amount = pcall(function() return pawn:GetLeanAmount() end)
    if ok and type(amount) == "number" and math.abs(amount) > 0.001 then
        S.leanCount = S.leanCount + 1
    end
    pcall(function() pawn:StopLeanLeft() end)
    pcall(function() pawn:StopLeanRight() end)
    pcall(function() pawn.RepLeanAmount = 0.0 end)
end

local function setFlyVertical(dir)
    local value = tonumber(dir) or 0
    S.flyVert = clamp(value, -1, 1)
    log("FLY VERT " .. tostring(S.flyVert))
    return S.flyVert
end

local function pawnMesh(pawn)
    if not pawn then return nil end
    for _, key in ipairs({ "Mesh", "SkeletalMesh", "CharacterMesh0" }) do
        local ok, comp = pcall(function() return pawn[key] end)
        if ok and isValid(comp) then return comp end
    end
    local ok, comp = pcall(function() return pawn:GetMesh() end)
    if ok and isValid(comp) then return comp end
    return nil
end




local function asComponent(v)
    if v == nil then return nil end
    local ok = pcall(function() return v:K2_GetComponentLocation() end)
    if ok then return v end
    return nil
end

local function pawnKey(pawn)
    local ok, n = pcall(function() return pawn:GetFullName() end)
    if not ok or type(n) ~= "string" then return nil end
    return n:match("([^%.]+)$")
end

local function collectPawnMeshes(pawn)
    local out = {}
    if not pawn then return out end
    local key = pawnKey(pawn)
    if key then
        local okList, list = pcall(function() return FindAllOf("SkeletalMeshComponent") end)
        if okList and list then
            for _, comp in pairs(list) do
                local okN, name = pcall(function() return comp:GetFullName() end)
                if okN and type(name) == "string" and name:find(key, 1, true) then
                    out[#out + 1] = { comp = comp, key = name }
                end
            end
        end
    end
    if #out == 0 then
        
        for _, k in ipairs({ "CharacterMesh0", "Mesh", "SkeletalMesh" }) do
            local ok, raw = pcall(function() return pawn[k] end)
            if ok and raw then
                local comp = asComponent(raw)
                if comp then out[#out + 1] = { comp = comp, key = k } end
            end
        end
    end
    if #out == 0 then
        local m = pawnMesh(pawn)
        if m then out[1] = { comp = m, key = "fallback" } end
    end
    local tag = tostring(key) .. "#" .. tostring(#out)
    if S.rotTag ~= tag then
        S.rotTag = tag
        log("ROT targets key=" .. tostring(key) .. " n=" .. tostring(#out)
            .. " first=" .. tostring(out[1] and out[1].key or "-"))
    end
    return out
end





local rotBaseYaw = 0.0

local function rotApply(yaw)
    local pawn = S.rotPawn
    if not pawn or not isValid(pawn) then return 0 end
    local ok = pcall(function()
        pawn:K2_SetActorRotation({ Pitch = 0.0, Yaw = yaw, Roll = 0.0 }, false)
    end)
    return ok and 1 or 0
end

rotBuild = function(pawn)
    if not pawn then return {} end
    S.rotPawn = pawn
    local okY, rot = pcall(function() return pawn:K2_GetActorRotation() end)
    rotBaseYaw = (okY and rot and rot.Yaw) or 0.0
    S.rotBaseYaw = rotBaseYaw
    local okF, flag = pcall(function() return pawn.bUseControllerRotationYaw end)
    S.rotYawFlagSaved = (okF and flag) or nil
    pcall(function() pawn.bUseControllerRotationYaw = false end)
    S.rotTargets = {}   
    return { pawn }
end

rotRelease = function()
    local pawn = S.rotPawn
    if pawn and isValid(pawn) then
        if S.rotBaseYaw then
            pcall(function()
                pawn:K2_SetActorRotation({ Pitch = 0.0, Yaw = S.rotBaseYaw, Roll = 0.0 }, false)
            end)
        end
        if S.rotYawFlagSaved ~= nil then
            local saved = S.rotYawFlagSaved
            pcall(function() pawn.bUseControllerRotationYaw = saved end)
        else
            pcall(function() pawn.bUseControllerRotationYaw = true end)
        end
    end
    S.rotPawn = nil
    S.rotTargets = nil
    S.rotYaw = 0.0
    S.rotLast = nil
    S.rotStart = nil
    S.rotYawFlagSaved = nil
    S.rotRefresh = 0
end

installRotHook = function()
    if S.rotHooked then return end
    S.rotHooked = true
    S.rotTried = true
    log("AUTO ROTATE drives pawn yaw")
end


local function rotProbe()
    local pawn = S.rotPawn
    local actorYaw, meshYaw, ctrlYaw = -1.0, -1.0, -1.0
    local yawFlag = "?"
    if pawn and isValid(pawn) then
        local okA, r = pcall(function() return pawn:K2_GetActorRotation() end)
        if okA and r and r.Yaw then actorYaw = r.Yaw end
        local okF, f = pcall(function() return pawn.bUseControllerRotationYaw end)
        if okF then yawFlag = tostring(f) end
        local meshes = collectPawnMeshes(pawn)
        if meshes[1] then
            local okM, mr = pcall(function() return meshes[1].comp:K2_GetComponentRotation() end)
            if okM and mr and mr.Yaw then meshYaw = mr.Yaw end
        end
    end
    local pc = getPC()
    if pc then
        local okC, cr = pcall(function() return pc:GetControlRotation() end)
        if okC and cr and cr.Yaw then ctrlYaw = cr.Yaw end
    end
    log(string.format("ROT probe on=%s yaw=%.1f count=%d actorYaw=%.1f meshYaw=%.1f ctrlYaw=%.1f ctrlRot=%s",
        tostring(S.autoRotateOn), S.rotYaw or 0.0, S.rotateCount or 0,
        actorYaw, meshYaw, ctrlYaw, yawFlag))
end

local function loadedMeshes()
    local ok, list = pcall(function() return FindAllOf("SkeletalMesh") end)
    local out = {}
    if not ok or not list then return out end
    for _, mesh in pairs(list) do
        local okName, name = pcall(function() return mesh:GetFullName() end)
        if okName and type(name) == "string" then out[#out + 1] = { name = name, mesh = mesh } end
    end
    table.sort(out, function(a, b) return a.name < b.name end)
    return out
end

local function findMeshByPath(path)
    if type(path) ~= "string" or path == "" then return nil end
    local want = path:gsub("\\", "/"):lower()
    local short = want:match("([^/]+)$") or want
    short = short:gsub("%.%w+$", "")
    local best = nil
    for _, entry in ipairs(loadedMeshes()) do
        local name = entry.name:lower()
        if name == want then return entry.mesh, entry.name end
        if name:find(want, 1, true) or (short ~= "" and name:find(short, 1, true)) then
            if best == nil then best = entry end
        end
    end
    if best then return best.mesh, best.name end
    return nil
end

local function setMeshAsset(comp, mesh)
    local ok, err = pcall(function() comp:SetSkeletalMeshAsset(mesh) end)
    if ok then return true, nil end
    local ok2, err2 = pcall(function() comp:SetSkeletalMesh(mesh, false) end)
    if ok2 then return true, nil end
    return false, tostring(err2 or err)
end

local function applyModel(path)
    local pawn = getPawn(getPC())
    local comp = pawnMesh(pawn)
    if not comp then
        log("MODEL: mesh component not found")
        return false
    end
    if S.modelOriginal == nil then
        local okCur, current = pcall(function() return comp:GetSkeletalMeshAsset() end)
        if okCur then S.modelOriginal = current end
    end
    local mesh, name = findMeshByPath(path)
    if not mesh then
        log("MODEL: not loaded -> " .. tostring(path))
        return false
    end
    local ok, err = setMeshAsset(comp, mesh)
    if not ok then
        log("MODEL: set failed " .. tostring(err))
        return false
    end
    S.modelApplied = true
    S.modelPath = path
    S.modelName = name
    S.modelCount = S.modelCount + 1
    log("MODEL applied: " .. tostring(name))
    return true
end



local function applyModelBots(path)
    local mesh, name = findMeshByPath(path)
    if not mesh then
        log("MODEL bots: not loaded -> " .. tostring(path))
        return 0
    end
    local okList, pawns = pcall(function() return FindAllOf("Pawn") end)
    if not okList or not pawns then
        log("MODEL bots: pawn list failed")
        return 0
    end
    local myPawn = getPawn(getPC())
    local total, done = 0, 0
    for _, pawn in pairs(pawns) do
        if isValid(pawn) and pawn ~= myPawn then
            local isLocalPlayer = false
            local ctrl = nil
            pcall(function() ctrl = pawn:GetController() end)
            if ctrl and isValid(ctrl) then
                pcall(function()
                    local cls = ctrl:GetClass():GetFName():ToString()
                    if cls:find("PlayerController", 1, true) then isLocalPlayer = true end
                end)
            end
            if not isLocalPlayer then
                total = total + 1
                local comp = pawnMesh(pawn)
                if comp then
                    if setMeshAsset(comp, mesh) then done = done + 1 end
                end
            end
        end
    end
    log("MODEL bots applied: " .. tostring(name) .. " count=" .. done .. "/" .. total)
    return done
end

local function restoreModel()
    local comp = pawnMesh(getPawn(getPC()))    if not comp or S.modelOriginal == nil then
        log("MODEL: nothing to restore")
        return false
    end
    local ok, err = setMeshAsset(comp, S.modelOriginal)
    if not ok then
        log("MODEL: restore failed " .. tostring(err))
        return false
    end
    S.modelApplied = false
    S.modelName = ""
    log("MODEL restored")
    return true
end






local EVA_DEFAULT = "/Game/MetroGame/Cosmetics/SponsorSkins/AsukaEVA/SK_Asuka_EVA.SK_Asuka_EVA"

local COSM_FILE = MOD_DIR .. "cosmetic_pool.txt"
local KAMUI_FILE = MOD_DIR .. "kamui_points.txt"
local KAMUI_MAP_FILE = MOD_DIR .. "kamui_map.txt"

local BODY_EXCLUDE = { "weapon", "backpack", "bag_", "hat", "helmet", "charm", "sticker", "decal", "badge", "emblem",
    "bike", "car_", "_car", "vehicle", "wheels", "tire", "motor", "truck", "boat", "drone",
    "rifle", "pistol", "knife", "shotgun", "sniper", "gun", "mag_", "muzzle" }

local function isBodyMesh(name)
    local n = string.lower(name)
    if not n:find("/cosmetics/", 1, true) then return false end
    for _, w in ipairs(BODY_EXCLUDE) do
        if n:find(w, 1, true) then return false end
    end
    return true
end

local function cosmeticPool()
    local pool = {}
    for _, entry in ipairs(loadedMeshes()) do
        if isBodyMesh(entry.name) then pool[#pool + 1] = entry end
    end
    return pool
end



local function cosmeticRemember(pool)
    local known = {}
    local f = io.open(COSM_FILE, "r")
    if f then
        for line in f:lines() do
            local p = line:match("^%s*(.-)%s*$")
            if p ~= "" then known[p] = true end
        end
        f:close()
    end
    local w = nil
    local added = 0
    for _, e in ipairs(pool) do
        local path = e.name:match("^%S+%s+(.+)$") or e.name
        if path and not known[path] then
            if not w then w = io.open(COSM_FILE, "a") end
            if w then w:write(path .. "\n"); w:close(); w = io.open(COSM_FILE, "a") end
            known[path] = true
            added = added + 1
        end
    end
    if w then w:close() end
    if added > 0 then log("COSMETIC pool grew +" .. added) end
end

local function cosmeticLoadSaved()
    local f = io.open(COSM_FILE, "r")
    if not f then return 0 end
    local n = 0
    for line in f:lines() do
        local p = line:match("^%s*(.-)%s*$")
        if p ~= "" then
            local ok, res = pcall(function() return LoadAsset(p) end)
            if ok and res ~= nil then
                
                local okn, nm = pcall(function() return res:GetFullName() end)
                if okn and type(nm) == "string" and nm ~= "" then
                    n = n + 1
                    
                    S.skinHold = S.skinHold or {}
                    S.skinHold[p] = res
                end
            end
        end
    end
    f:close()
    log("COSMETIC restored from file: " .. n)
    return n
end

local function evaEnsureDefault()
    local ok, res = pcall(function() return LoadAsset(EVA_DEFAULT) end)
    if ok and res ~= nil then
        local okn, nm = pcall(function() return res:GetFullName() end)
        if okn and type(nm) == "string" and nm ~= "" then
            log("EVA: default skin loaded")
            return true
        end
    end
    log("EVA: default skin load failed " .. tostring(res))
    return false
end

local function toggleEva(force)
    if force == nil then S.evaOn = not S.evaOn else S.evaOn = (force == true) end
    S.evaDone = {}
    if S.evaOn then
        cosmeticLoadSaved()
        evaEnsureDefault()
        if #cosmeticPool() == 0 then
            S.evaOn = false
            log("BOT SKIN: no skin mesh available, keep OFF")
        end
    end
    log("BOT SKIN " .. (S.evaOn and "ON" or "OFF") .. " pool=" .. #cosmeticPool())
    local f = io.open(MOD_DIR .. "eva_state.txt", "w")
    if f then f:write(S.evaOn and "1" or "0"); f:close() end
    return S.evaOn
end

local function isPlayerPawn(pawn)
    local ctrl = nil
    pcall(function() ctrl = pawn:GetController() end)
    if ctrl and isValid(ctrl) then
        local ok, cls = pcall(function() return ctrl:GetClass():GetFName():ToString() end)
        if ok and type(cls) == "string" and cls:find("PlayerController", 1, true) then return true end
    end
    return false
end


local AI_SKIP_TOKENS = {
    boss = 1, elite = 1, brute = 1, heavy = 1, titan = 1, giant = 1,
    mech = 1, robot = 1, android = 1, turret = 1, drone = 1, sentry = 1,
    vehicle = 1, bike = 1, car = 1, truck = 1,
    dog = 1, wolf = 1, hound = 1, animal = 1, monster = 1, mutant = 1,
    zombie = 1, creature = 1, spider = 1, insect = 1, rat = 1, bird = 1,
    bear = 1, pig = 1, crawler = 1, stalker = 1,
}


local MESH_SKIP_TOKENS = {
    creature = 1, monster = 1, mutant = 1, zombie = 1, crawler = 1,
    dog = 1, wolf = 1, hound = 1, animal = 1, bear = 1, pig = 1, deer = 1, boar = 1,
    spider = 1, insect = 1, rat = 1, bird = 1, bat = 1,
    mech = 1, robot = 1, turret = 1, drone = 1, sentry = 1,
    vehicle = 1, bike = 1, car = 1, truck = 1, boat = 1,
    titan = 1, giant = 1,
}


local function tokensOf(s)
    local out = {}
    if type(s) ~= "string" then return out end
    local low = s:lower()
    for t in string.gmatch(low, "[%a%d]+") do out[t] = true end
    for t in string.gmatch(s, "%u?%l+") do out[t:lower()] = true end
    return out
end




local BOSS_HP_MIN = 1500

local function skipReason(pawn, full)
    local cls = ""
    pcall(function() cls = pawn:GetClass():GetFName():ToString() end)
    local tk = tokensOf(cls)
    for k in pairs(AI_SKIP_TOKENS) do
        if tk[k] then return "class:" .. cls end
    end
    
    if cls:lower():find("boss", 1, true) then return "class:" .. cls end
    
    local comp = pawnMesh(pawn)
    if comp then
        local okm, m = pcall(function() return comp:GetSkeletalMeshAsset() end)
        if okm and m ~= nil then
            local okn, mn = pcall(function() return m:GetFullName() end)
            if okn and type(mn) == "string" and mn ~= "" then
                local tk2 = tokensOf(mn)
                for k in pairs(MESH_SKIP_TOKENS) do
                    if tk2[k] then return "mesh:" .. (mn:match("([^%.]+)$") or mn) end
                end
            end
        end
    end
    
    local okS, sc = pcall(function() return pawn:GetActorScale3D() end)
    if okS and sc then
        local sx, sz = nil, nil
        pcall(function() sx = sc.X; sz = sc.Z end)
        if type(sx) == "number" and type(sz) == "number" and (sx > 1.35 or sz > 1.35) then
            return "scale:" .. tostring(sx)
        end
    end
    
    
    local hp = readNumber(pawn, "Health")
    local maxHp = readNumber(pawn, "MaxHealth") or readNumber(pawn, "HealthMax") or readNumber(pawn, "MaxHP")
    local peak = maxHp or hp
    if type(peak) == "number" then
        S.hpSeen = S.hpSeen or {}
        local tag = (cls ~= "" and cls or "?") .. "#" .. tostring(math.floor(peak + 0.5))
        if not S.hpSeen[tag] then
            S.hpSeen[tag] = true
            log("BOT HP cur=" .. tostring(hp) .. " max=" .. tostring(maxHp) .. " @" .. tag)
        end
        if peak >= BOSS_HP_MIN then return "hp:" .. tostring(peak) end
    end
    return nil
end


local function chooseSkin(pawn, pool)
    
    if type(pool) ~= "table" or #pool == 0 then return nil, "empty" end
    return pool[math.random(#pool)], "random"
end



local function applyEvaBots()
    if not S.evaOn then return 0 end
    local pool = cosmeticPool()
    if #pool == 0 then return 0 end
    if S.cosPoolSize ~= #pool then
        S.cosPoolSize = #pool
        cosmeticRemember(pool)
    end
    local okList, pawns = pcall(function() return FindAllOf("Pawn") end)
    if not okList or not pawns then return 0 end
    local myPawn = getPawn(getPC())
    local myName = nil
    if myPawn then
        local okn, mn = pcall(function() return myPawn:GetFullName() end)
        if okn and type(mn) == "string" then myName = mn end
    end
    S.evaDone = S.evaDone or {}
    S.skipLogged = S.skipLogged or {}
    local changed, skipped, kept = 0, 0, 0
    for _, pawn in pairs(pawns) do
        if isValid(pawn) and pawn ~= myPawn and not isPlayerPawn(pawn) then
            local okName, full = pcall(function() return pawn:GetFullName() end)
            if okName and type(full) == "string" and full ~= myName and not S.evaDone[full] then
                local why = skipReason(pawn, full)
                if why then
                    
                    S.evaDone[full] = "skip"
                    kept = kept + 1
                    if not S.skipLogged[why] then
                        S.skipLogged[why] = true
                        log("BOT SKIN keep " .. why .. " @" .. full)
                    end
                else
                    local comp = pawnMesh(pawn)
                    if comp then
                        local pick, tier = chooseSkin(pawn, pool)
                        if pick == nil and type(tier) == "string" and tier:sub(1, 8) == "original" then
                            S.evaDone[full] = "keep"
                            kept = kept + 1
                            if not S.skipLogged[tier] then
                                S.skipLogged[tier] = true
                                log("BOT SKIN keep " .. tier .. " @" .. full)
                            end
                        elseif pick and setMeshAsset(comp, pick.mesh) then
                            S.evaDone[full] = true
                            changed = changed + 1
                            S.evaCount = S.evaCount + 1
                            log("SKIN applied [" .. tostring(tier) .. "] " .. full .. " <- " .. pick.name)
                        else
                            skipped = skipped + 1
                        end
                    else
                        skipped = skipped + 1
                    end
                end
            end
        end
    end
    if changed > 0 or kept > 0 then
        log("BOT SKIN: changed=" .. changed .. " kept=" .. kept .. " skipped=" .. skipped .. " pool=" .. #pool)
    end
    return changed
end


local function probeAi()
    local okList, pawns = pcall(function() return FindAllOf("Pawn") end)
    if not okList or not pawns then log("AI probe: no pawns") return end
    local seen = {}
    for _, pawn in pairs(pawns) do
        if isValid(pawn) and not isPlayerPawn(pawn) then
            local cls, mesh = "?", "?"
            pcall(function() cls = pawn:GetClass():GetFName():ToString() end)
            local comp = pawnMesh(pawn)
            if comp then
                pcall(function() mesh = comp.SkeletalMeshAsset:GetFullName() end)
            end
            local sc = 1
            pcall(function() sc = pawn:GetActorScale3D().X end)
            local key = cls .. "|" .. tostring(mesh)
            if not seen[key] then
                seen[key] = true
                log(string.format("AI %s scale=%.2f mesh=%s", cls, (type(sc) == "number" and sc or 1), tostring(mesh)))
            end
        end
    end
    log("AI probe done, distinct=" .. #pawns)
end


local BOTPROP_KEYS = {
    "Accuracy", "AimAccuracy", "AimingAccuracy", "BaseAccuracy", "AccuracyModifier", "AccuracyScale",
    "Precision", "AimPrecision", "AimSkill", "Skill", "SkillLevel", "BotSkill", "BotLevel",
    "Difficulty", "DifficultyLevel", "ReactionTime", "AimTime", "AimDelay", "TimeToAim", "AimSpeed",
    "SightRadius", "SightAngle", "VisionRadius", "VisionAngle", "AlertRadius", "HearingRadius",
    "DamageMultiplier", "DamageScale", "WeaponDamage", "Damage", "BaseDamage", "BulletDamage",
    "FireRate", "FireInterval", "ShotInterval", "BurstInterval", "BurstCount", "BurstSize",
    "RPM", "RoundsPerMinute", "RateOfFire", "MagazineSize", "MagSize",
    "Spread", "ShotSpread", "WeaponSpread", "AimSpread", "HipSpread", "BaseSpread",
    "SpreadAngle", "SpreadMultiplier", "Dispersion", "AccuracyRadius", "AimError", "ErrorAngle", "Recoil",
    "ProjectileSpeed", "MuzzleVelocity",
    "MovementSpeed", "MoveSpeed", "WalkSpeed", "MaxWalkSpeed",
    "AimJitter", "AimNoise", "AimDeviation", "AimTolerance", "HitChance", "MissChance",
    "ShotProbability", "CombatSkill", "CombatLevel", "AiLevel", "BotAim", "Aggressiveness",
    "Health", "MaxHealth",
}

local function probeObjProps(label, obj, seen)
    if obj == nil then return end
    seen = seen or {}
    local nm = "?"
    pcall(function() nm = obj:GetFullName() end)
    if type(nm) ~= "string" or seen[nm] then return end
    seen[nm] = true
    local hits = {}
    for _, k in ipairs(BOTPROP_KEYS) do
        local v = readNumber(obj, k)
        if v then hits[#hits + 1] = k .. "=" .. tostring(v) end
    end
    log("BOTPROP " .. label .. " -> " .. (#hits > 0 and table.concat(hits, " ") or "(none)"))
end

local function probeBotProps()
    local ok, pawns = pcall(function() return FindAllOf("Pawn") end)
    if not ok or not pawns then log("BOTPROP no pawns") return end
    local seen, n = {}, 0
    for _, pawn in pairs(pawns) do
        if isValid(pawn) and not isPlayerPawn(pawn) and n < 3 then
            local cls = "?"
            pcall(function() cls = pawn:GetClass():GetFName():ToString() end)
            if not seen[cls] then
                seen[cls] = true
                n = n + 1
                probeObjProps("pawn:" .. cls, pawn)
                local ctrl = nil
                pcall(function() ctrl = pawn:GetController() end)
                if ctrl and isValid(ctrl) then
                    local cn = "?"
                    pcall(function() cn = ctrl:GetClass():GetFName():ToString() end)
                    probeObjProps("ctrl:" .. cn, ctrl)
                    local bb = nil
                    pcall(function() bb = ctrl.Blackboard end)
                    if bb then probeObjProps("blackboard", bb) end
                end
                for _, wk in ipairs({ "Weapon", "EquippedWeapon", "CurrentWeapon", "MainWeapon" }) do
                    local w = nil
                    pcall(function() w = pawn[wk] end)
                    if w then probeObjProps("weapon:" .. wk, w) end
                end
            end
        end
    end
    log("BOTPROP done")
end


local function probeGear()
    log("GEAR start")
    local okList, comps = pcall(function() return FindAllOf("SkeletalMeshComponent") end)
    log("GEAR list ok=" .. tostring(okList) .. " type=" .. type(comps))
    if not okList or not comps then return end
    local myPawn = getPawn(getPC())
    local seen = {}
    local n = 0
    for _, c in pairs(comps) do
        if isValid(c) then
            local ok, owner = pcall(function() return c:GetOwner() end)
            if ok and owner and owner ~= myPawn then
                local cc = "?"
                pcall(function() cc = owner:GetClass():GetFullName() end)
                local low = type(cc) == "string" and cc:lower() or ""
                if low:find("character", 1, true) or low:find("bot", 1, true) or low:find("enemy", 1, true) then
                    if not low:find("point", 1, true) and not low:find("preview", 1, true) and not low:find("player", 1, true) then
                        local cname, meshName = "?", "?"
                        pcall(function() cname = c:GetFullName() end)
                        pcall(function() local a = c.SkeletalMesh; if a then meshName = a:GetFullName() end end)
                        local key = tostring(cname)
                        if not seen[key] then
                            seen[key] = true
                            n = n + 1
                            if n <= 120 then
                                log("GEAR2 " .. tostring(cc):match("([^%.]+)$") .. " | " .. tostring(cname):match("([^%.]+)$")
                                    .. " | mesh=" .. tostring(meshName):match("([^%.]+)$"))
                            end
                        end
                    end
                end
            end
        end
    end
    log("GEAR2 done n=" .. tostring(n))
end





local function keyDown(pc, name)
    if not S.keyOk or not pc then return false end
    local k = S.keys[name]
    if not k then
        k = { KeyName = FName(name) }
        S.keys[name] = k
    end
    local ok, down = pcall(function() return pc:IsInputKeyDown(k) end)
    if not ok then
        S.keyOk = false
        if not S.keyWarned then
            S.keyWarned = true
            log("IsInputKeyDown unavailable; vertical keys disabled")
        end
        return false
    end
    return down == true
end

local function camVectors(pc)
    local ok, rot = pcall(function() return pc:GetControlRotation() end)
    if not ok or rot == nil then return nil, nil end
    local km = H.GetKismetMathLibrary()
    if not isValid(km) then return nil, nil end
    local ok1, f = pcall(function() return km:GetForwardVector(rot) end)
    local ok2, r = pcall(function() return km:GetRightVector(rot) end)
    if ok1 and ok2 and f and r then return f, r end
    return nil, nil
end








local function toggleDanceMove(force)
    if force == nil then S.danceMoveOn = not S.danceMoveOn else S.danceMoveOn = (force == true) end
    S.danceHold = 0
    log("DANCE MOVE " .. (S.danceMoveOn and "ON" or "OFF"))
    return S.danceMoveOn
end




local function danceCM(pawn)
    if S.danceCM and isValid(S.danceCM) then
        local ok, o = pcall(function() return S.danceCM:GetOwner() end)
        if ok and o == pawn then return S.danceCM end
    end
    S.danceCM = nil
    local okAll, all = pcall(FindAllOf, "CharacterMovementComponent")
    if not okAll or type(all) ~= "table" then return nil end
    for _, c in ipairs(all) do
        local ok, o = pcall(function() return c:GetOwner() end)
        if ok and o == pawn then
            S.danceCM = c
            return c
        end
    end
    return nil
end

local function danceWalkSpeed(cm)
    local sp = nil
    if cm then
        local ok, v = pcall(function() return cm.MaxWalkSpeed end)
        if ok and type(v) == "number" and v > 50 and v < 3000 then sp = v end
    end
    if not sp then
        sp = CONFIG.DANCE_SPEED
        if S.speedOn then sp = sp * (CONFIG.MOVE_SPEED_MULT or 1.0) end
    end
    if sp > 900 then sp = 900 end
    return sp
end

local function danceVelocity(cm, pawn)
    if cm then
        local ok, v = pcall(function() return cm.Velocity end)
        if ok and v then
            local vx = v.X or 0.0
            local vy = v.Y or 0.0
            return math.sqrt(vx * vx + vy * vy)
        end
    end
    local ok2, vx, vy = pcall(function()
        local v = pawn:GetVelocity()
        return v.X or 0.0, v.Y or 0.0
    end)
    if ok2 then return math.sqrt(vx * vx + vy * vy) end
    return -1.0
end

local function applyDanceMove(pc, pawn)
    if not isValid(pawn) then return end
    local cm = danceCM(pawn)
    local fwd, right = camVectors(pc)
    if not fwd then return end
    local kf = (keyDown(pc, "W") and 1 or 0) - (keyDown(pc, "S") and 1 or 0)
    local kr = (keyDown(pc, "D") and 1 or 0) - (keyDown(pc, "A") and 1 or 0)
    S.danceKeys = kf * 2 + kr
    if kf == 0 and kr == 0 and cm then
        
        local okv, iv = pcall(function() return cm:GetLastInputVector() end)
        if okv and iv and (math.abs(iv.X or 0.0) + math.abs(iv.Y or 0.0)) > 1.0 then
            local fdot = iv.X * fwd.X + iv.Y * fwd.Y
            local rdot = iv.X * right.X + iv.Y * right.Y
            if math.abs(fdot) > math.abs(rdot) then kf = (fdot > 0) and 1 or -1
            else kr = (rdot > 0) and 1 or -1 end
        end
    end
    if kf == 0 and kr == 0 then
        S.danceHold = 0
        return
    end
    if S.danceForce and S.danceForce ~= 0 then kf = S.danceForce; kr = 0 end
    local vel = danceVelocity(cm, pawn)
    S.danceVel = vel
    if vel > 60 then
        
        S.danceHold = 0
        return
    end
    S.danceHold = (S.danceHold or 0) + 1
    if S.danceHold < 3 then return end

    local dx = fwd.X * kf + right.X * kr
    local dy = fwd.Y * kf + right.Y * kr
    local len = math.sqrt(dx * dx + dy * dy)
    if len < 0.0001 then return end

    local speed = danceWalkSpeed(cm)
    if keyDown(pc, "LeftShift") then speed = speed * 1.6 end

    local ux, uy = dx / len, dy / len

    
    if cm then
        if (S.dancePushCd or 0) <= 0 then
            pcall(function() cm:SetMovementMode(1, 0) end)
            S.dancePushCd = 20
        else
            S.dancePushCd = S.dancePushCd - 1
        end
        pcall(function() cm:AddInputVector({ X = ux, Y = uy, Z = 0.0 }, true) end)
        if speed > 0 then
            pcall(function() cm.MaxWalkSpeed = speed end)
        end
        local v2 = danceVelocity(cm, pawn)
        if v2 and v2 > 60 then
            S.danceVel = v2
            S.dancePushCount = (S.dancePushCount or 0) + 1
            S.dancePushLog = (S.dancePushLog or 0) + 1
            if S.dancePushLog == 1 or S.dancePushLog % 60 == 0 then
                log(string.format("DANCE push cnt=%d vel=%.0f sp=%.0f keys=%d",
                    S.dancePushCount, v2, speed, S.danceKeys or 0))
            end
            return
        end
    end

    local step = speed * (CONFIG.TICK_MS / 1000.0)
    local okl, loc = pcall(function() return pawn:K2_GetActorLocation() end)
    if not okl or not loc then return end
    local target = {
        X = loc.X + dx / len * step,
        Y = loc.Y + dy / len * step,
        Z = loc.Z,
    }
    local hit = {}
    local moved = false
    local ok3, res3 = pcall(function() return pawn:K2_SetActorLocation(target, false, hit, true) end)
    if ok3 and res3 == true then moved = true end
    if not moved then
        local ok1, res1 = pcall(function() return pawn:K2_SetActorLocation(target, true, hit, false) end)
        if ok1 and res1 == true then moved = true end
    end
    if not moved then
        local ok2, res2 = pcall(function() return pawn:K2_SetActorLocation(target, false, hit, false) end)
        if ok2 and res2 == true then moved = true end
    end
    if moved then
        S.danceMoveCount = (S.danceMoveCount or 0) + 1
        S.danceLogTick = (S.danceLogTick or 0) + 1
        if S.danceLogTick == 1 or S.danceLogTick % 40 == 0 then
            log(string.format("DANCE move cnt=%d step=%.1f keys=%d vel=%.1f sp=%.0f",
                S.danceMoveCount, step, S.danceKeys or 0, vel, speed))
        end
    end
end

local function danceProbe(pc, pawn)
    local fwd, right = camVectors(pc)
    local cm = isValid(pawn) and danceCM(pawn) or nil
    local ai = isValid(pawn) and (S.danceAI or nil) or nil
    local moName = nil
    if ai then
        local _, nm = currentMontage(ai)
        moName = nm
    end
    print(string.format("DANCE probe on=%s hold=%d cnt=%d keys=%s vel=%.1f cm=%s clip=%s now=%s replay=%d",
        tostring(S.danceMoveOn), S.danceHold or 0, S.danceMoveCount or 0,
        tostring(S.danceKeys or 0), S.danceVel or -1.0, tostring(cm ~= nil),
        tostring(S.danceMontageName), tostring(moName), S.danceReplayCount or 0))
end


local function restoreMultiJump(pawn)
    if S.jumpSaved ~= nil and isValid(pawn) then
        writeNumber(pawn, "JumpMaxCount", S.jumpSaved)
    end
    S.jumpSaved = nil
    S.jumpApplied = false
end

local function applyMultiJump(pawn)
    if not isValid(pawn) then return end
    if S.jumpSaved == nil then
        S.jumpSaved = readNumber(pawn, "JumpMaxCount") or 1.0
    end
    local wanted = math.floor(clamp(CONFIG.JUMP_MAX_COUNT, 2.0, 10.0))
    if not S.jumpApplied or readNumber(pawn, "JumpMaxCount") ~= wanted then
        writeNumber(pawn, "JumpMaxCount", wanted)
    end
    S.jumpApplied = true
end

local function toggleMultiJump(force)
    S.multiJumpOn = force == nil and (not S.multiJumpOn) or (force == true)
    local pawn = getPawn(getPC())
    if S.multiJumpOn then
        applyMultiJump(pawn)
    else
        restoreMultiJump(pawn)
    end
    log(string.format("MULTI JUMP %s count=%d", S.multiJumpOn and "ON" or "OFF",
        math.floor(clamp(CONFIG.JUMP_MAX_COUNT, 2.0, 10.0))))
end






local AMMO_CLASSES = {
    "MetroWeaponInstance",
    "MetroWeaponRuntime",
    "MetroEquippedWeapon",
    "MetroWeaponComponent",
    "MetroPlayerWeapon",
    "MetroInventoryComponent",
    "MetroItemStack",
}
local AMMO_READ = { "AmmoInMagazine", "MagazineAmmo", "CurrentAmmo", "ClipAmmo", "Ammo", "LoadedAmmo", "BulletsInMagazine", "AmmoCount" }
local AMMO_MAX = { "MagazineSize", "MagazineCapacity", "MaxAmmoInMagazine", "ClipSize", "MaxAmmo", "AmmoCapacity" }

local COOLDOWN_CLASSES = {
    "MetroAbility",
    "MetroAbilityComponent",
    "MetroSkillComponent",
    "MetroPlayerAbility",
    "MetroEquipmentInstance",
}
local COOLDOWN_FIELDS = {
    "Cooldown", "CooldownRemaining", "RemainingCooldown", "CooldownTime",
    "CurrentCooldown", "CooldownTimer", "ChargeCooldown", "AbilityCooldown",
}
local COOLDOWN_INNER = { "Value", "Current", "Remaining", "Time", "TimeLeft", "Duration", "RemainingTime", "Elapsed" }

local function classList(cls)
    local ok, list = pcall(function() return FindAllOf(cls) end)
    if ok and list then return list end
    return nil
end



local function playerObjects()
    local now = os.time()
    if S.objCache and S.objCacheT and now - S.objCacheT < 2 then return S.objCache end
    local out = {}
    local pc = getPC()
    local pawn = getPawn(pc)
    if isValid(pawn) then out[#out + 1] = pawn end
    if isValid(pc) then
        out[#out + 1] = pc
        local okState, state = pcall(function() return pc.PlayerState end)
        if okState and isValid(state) then out[#out + 1] = state end
    end
    
        
    S.objCache = out
    S.objCacheT = now
    return out
end


local function refillAmmo(obj)
    if not isValid(obj) then return 0 end
    local cap = nil
    for _, name in ipairs(AMMO_MAX) do
        local v = readNumber(obj, name)
        if v and v > 0 and v < 100000 then
            cap = v
            break
        end
    end
    for _, name in ipairs(AMMO_READ) do
        local v = readNumber(obj, name)
        if v then
            local want = cap or 9999.0
            if v < want then
                if writeNumber(obj, name, want) then return 1 end
            else
                return 1
            end
        end
    end
    return 0
end

local function applyInfiniteAmmo()
    if not S.ammoOn then return 0 end
    local count = 0
    for _, obj in ipairs(playerObjects()) do count = count + refillAmmo(obj) end
    for _, cls in ipairs(AMMO_CLASSES) do
        local list = classList(cls)
        if list then
            for _, obj in pairs(list) do count = count + refillAmmo(obj) end
        end
    end
    S.ammoCount = count
    return count
end

local function toggleInfiniteAmmo(force)
    S.ammoOn = force == nil and (not S.ammoOn) or (force == true)
    if S.ammoOn then
        local n = applyInfiniteAmmo()
        log(string.format("INFINITE AMMO ON (%d objects)", n))
    else
        S.ammoCount = 0
        log("INFINITE AMMO OFF")
    end
end

local function zeroCooldown(obj)
    local count = 0
    if not isValid(obj) then return 0 end
    for _, name in ipairs(COOLDOWN_FIELDS) do
        local v = readNumber(obj, name)
        if v and v > 0.001 then
            if writeNumber(obj, name, 0.0) then count = count + 1 end
        end
    end
    return count
end

local function applyNoCooldown()
    if not S.cooldownOn then return 0 end
    local count = 0
    local targets = playerObjects()
    for _, cls in ipairs(COOLDOWN_CLASSES) do
        local list = classList(cls)
        if list then
            for _, obj in pairs(list) do if isValid(obj) then targets[#targets + 1] = obj end end
        end
    end
    for _, obj in ipairs(targets) do
        count = count + zeroCooldown(obj)
        
        local okc, inner = pcall(function() return obj.Cooldown end)
        if okc and inner and type(inner) == "userdata" then
            for _, name in ipairs(COOLDOWN_INNER) do
                local v = readNumber(inner, name)
                if v and v > 0.001 then
                    if writeNumber(inner, name, 0.0) then count = count + 1 end
                end
            end
        end
    end
    S.cooldownCount = count
    return count
end

local function toggleNoCooldown(force)
    S.cooldownOn = force == nil and (not S.cooldownOn) or (force == true)
    if S.cooldownOn then
        local n = applyNoCooldown()
        log(string.format("NO COOLDOWN ON (%d fields)", n))
    else
        S.cooldownCount = 0
        log("NO COOLDOWN OFF")
    end
end







local GOD_HOOK_OK = false
local GOD_HITS = 0
local function hookArg(p)
    if p == nil then return nil end
    local ok, v = pcall(function() return p:get() end)
    if ok and v ~= nil then return v end
    return p
end

local function sameObject(a, b)
    if a == nil or b == nil then return false end
    local okA, addrA = pcall(function() return a:GetAddress() end)
    local okB, addrB = pcall(function() return b:GetAddress() end)
    if okA and okB and addrA and addrB then return addrA == addrB end
    return false
end

local GOD_FIELDS = {}
local function godTopUp(pawn)
    if not isValid(pawn) then return end
    if not S.godOn then
        if S.godNoDamage then
            pcall(function() pawn.bCanBeDamaged = true end)
            S.godNoDamage = false
        end
        return
    end
    
    if not S.godNoDamage then
        local ok = pcall(function() pawn.bCanBeDamaged = false end)
        S.godNoDamage = ok
        log("GOD bCanBeDamaged=false -> " .. tostring(ok))
    end
    
    for _, pair in ipairs({
        { "Health", "MaxHealth" }, { "CurrentHealth", "MaxHealth" }, { "CurrentHealth", "MaxHealthValue" },
        { "HP", "MaxHP" }, { "health", "maxHealth" }, { "HealthValue", "HealthMaxValue" },
        { "Health", "HealthMax" }, { "CurrentHP", "MaxHP" },
    }) do
        local cur = readNumber(pawn, pair[1])
        local max = readNumber(pawn, pair[2])
        if cur and max and max > 0 then
            if not GOD_FIELDS[pair[1]] then
                GOD_FIELDS[pair[1]] = true
                log("GOD field hit " .. pair[1] .. "/" .. pair[2] .. " = " .. tostring(cur) .. "/" .. tostring(max))
            end
            if cur < max then
                writeNumber(pawn, pair[1], max)
                GOD_HITS = GOD_HITS + 1
            end
            break
        end
    end
end



local HEALTH_CANDIDATES = {
    "Health", "MaxHealth", "CurrentHealth", "MaxHealthValue", "HealthValue", "HealthMax",
    "HP", "MaxHP", "CurrentHP", "hp", "health", "maxHealth", "Life", "Lives",
}
local function probeHealth(pawn)
    if not isValid(pawn) then return end
    local name = "?"
    pcall(function() name = pawn:GetFullName() end)
    if S.healthProbed == name then return end
    S.healthProbed = name
    local hit = {}
    for _, key in ipairs(HEALTH_CANDIDATES) do
        local v = readNumber(pawn, key)
        if v then hit[#hit + 1] = key .. "=" .. tostring(v) end
    end
    if #hit == 0 then
        log("HPROBE no numeric health field on " .. name)
    else
        log("HPROBE " .. table.concat(hit, " ") .. " @ " .. name)
    end
end

local function toggleGod(force)
    if force ~= nil then S.godOn = force else S.godOn = not S.godOn end
    GOD_HITS = 0
    
    
    S.godNoDamage = false
    log("GOD " .. (S.godOn and "ON" or "OFF"))
end

GOD_HOOK_OK = pcall(RegisterHook, "/Script/Engine.Actor:ReceiveAnyDamage",
    function(self, Damage, DamageType, InstigatedBy, DamageCauser)
        if not S.godOn then return end
        local victim = hookArg(self)
        if victim == nil then return end
        local pc = getPC()
        local pawn = pc and getPawn(pc) or nil
        if pawn == nil or not sameObject(victim, pawn) then return end
        pcall(function() Damage:set(0.0) end)
        GOD_HITS = GOD_HITS + 1
        if GOD_HITS == 1 then log("GOD blocked first hit") end
    end)
log("God hook " .. tostring(GOD_HOOK_OK))



local function collectGunComps(want)
    local out = {}
    local ok, list = pcall(function() return FindAllOf("StaticMeshComponent") end)
    if not ok or not list then return out end
    for _, comp in pairs(list) do
        if isValid(comp) then
            local okm, mesh = pcall(function() return comp.StaticMesh end)
            if okm and mesh then
                local okn, name = pcall(function() return mesh:GetFullName() end)
                if okn and name and name:find("WEP") then
                    out[#out + 1] = { comp = comp, name = name:gsub("^.*/", ""):gsub("%..*$", "") }
                    if #out >= want then break end
                end
            end
        end
    end
    return out
end

local function clearGunSoul()
    local hit = {}
    for _, entry in ipairs(S.gunSoulComps) do
        local comp = entry.comp
        
        if isValid(comp) then
            pcall(function() comp:K2_DetachFromComponent(0, false) end)
            pcall(function() comp:SetWorldScale3D({ X = 1.0, Y = 1.0, Z = 1.0 }) end)
            if entry.loc then
                pcall(function() comp:K2_SetWorldLocation(entry.loc, false, hit, false) end)
            end
            if entry.rot then
                pcall(function() comp:K2_SetWorldRotation(entry.rot, false, hit, false) end)
            end
        end
    end
    S.gunSoulComps = {}
    S.gunSoulCount = 0
    S.gunSoulNames = {}
    S.gunSoulRetry = 0
end

local function buildGunSoul(pawn)
    local picked = collectGunComps(CONFIG.GUNSOUL_COUNT)
    if #picked == 0 then return 0 end
    local root = nil
    pcall(function() root = pawn:GetRootComponent() end)
    for i, entry in ipairs(picked) do
        local comp = entry.comp
        local loc, rot = nil, nil
        pcall(function() loc = comp:K2_GetComponentLocation() end)
        pcall(function() rot = comp:K2_GetComponentRotation() end)
        pcall(function() comp:K2_DetachFromComponent(1, 1, 1, false) end)
        pcall(function() comp:SetMobility(2) end)
        if root then pcall(function() comp:K2_AttachToComponent(root, "", 0, false) end) end
        pcall(function() comp:SetVisibility(true, true) end)
        pcall(function() comp:SetHiddenInGame(false, true) end)
        
        
        pcall(function() comp:SetUsingAbsoluteLocation(true) end)
        pcall(function() comp:SetUsingAbsoluteRotation(true) end)
        pcall(function() comp:SetUsingAbsoluteScale(true) end)
        pcall(function() comp:SetWorldScale3D({ X = CONFIG.GUNSOUL_SCALE, Y = CONFIG.GUNSOUL_SCALE, Z = CONFIG.GUNSOUL_SCALE }) end)
        
        local stencil = (i - 1) % 4 + 1
        pcall(function() comp:SetRenderCustomDepth(true) end)
        pcall(function() comp:SetCustomDepthStencilValue(stencil) end)
        S.gunSoulComps[#S.gunSoulComps + 1] = { comp = comp, loc = loc, rot = rot, name = entry.name, stencil = stencil }
        S.gunSoulNames[#S.gunSoulNames + 1] = entry.name
    end
    S.gunSoulCount = #S.gunSoulComps
    log(string.format("GUN SOUL built %d comps: %s", S.gunSoulCount, table.concat(S.gunSoulNames, ",")))
    return S.gunSoulCount
end

local function applyGunSoul(pawn)
    if not S.gunSoulOn then return end
    if not isValid(pawn) then return end
    if #S.gunSoulComps == 0 then
        S.gunSoulRetry = (S.gunSoulRetry or 0) + 1
        if S.gunSoulRetry % 30 ~= 0 then return end
        if buildGunSoul(pawn) == 0 then return end
    else
        
        
        for i = 1, #S.gunSoulComps do
            if not isValid(S.gunSoulComps[i].comp) then
                log("GUN SOUL cache stale, rebuild")
                S.gunSoulComps = {}
                S.gunSoulCount = 0
                S.gunSoulNames = {}
                S.gunSoulRetry = 29
                return
            end
        end
    end
    S.gunSoulAngle = (S.gunSoulAngle + 90.0 * (CONFIG.TICK_MS / 1000.0)) % 360.0
    local origin = pawn:K2_GetActorLocation()
    local total = #S.gunSoulComps
    local gunSoulHit = S.gunSoulHit or {}
    S.gunSoulHit = gunSoulHit
    for i, entry in ipairs(S.gunSoulComps) do
        local angle = math.rad(S.gunSoulAngle + (i - 1) * (360.0 / total))
        local x = origin.X + math.cos(angle) * CONFIG.GUNSOUL_RADIUS
        local y = origin.Y + math.sin(angle) * CONFIG.GUNSOUL_RADIUS
        local z = origin.Z + 60.0
        pcall(function()
            entry.comp:K2_SetWorldLocation({ X = x, Y = y, Z = z }, false, gunSoulHit, false)
            entry.comp:K2_SetWorldRotation({ Pitch = 0.0, Yaw = S.gunSoulAngle * 2.0, Roll = 20.0 }, false, gunSoulHit, false)
        end)
    end
end

local function toggleGunSoul(force)
    S.gunSoulOn = force == nil and (not S.gunSoulOn) or (force == true)
    if not S.gunSoulOn then
        clearGunSoul()
        log("GUN SOUL OFF")
    else
        local pawn = getPawn(getPC())
        S.gunSoulRetry = 0
        buildGunSoul(pawn)
        log(string.format("GUN SOUL ON (%d comps)", S.gunSoulCount))
    end
end







local function kamuiRead()
    local out = {}
    local f = io.open(KAMUI_FILE, "r")
    if not f then return out end
    for line in f:lines() do
        
        local fields = {}
        for piece in string.gmatch(line, "([^|]*)") do fields[#fields + 1] = piece end
        local map, name, x, y, z
        if #fields >= 5 then
            map, name, x, y, z = fields[1], fields[2], fields[3], fields[4], fields[5]
        elseif #fields == 4 then
            map, name, x, y, z = "未标注", fields[1], fields[2], fields[3], fields[4]
        end
        local nx, ny, nz = tonumber(x), tonumber(y), tonumber(z)
        if nx and ny and nz then
            if name == nil or name == "" then name = "P" .. tostring(#out + 1) end
            if map == nil or map == "" then map = "未标注" end
            out[#out + 1] = { map = map, name = name, x = nx, y = ny, z = nz }
        end
    end
    f:close()
    return out
end

local function kamuiWrite(points)
    local f = io.open(KAMUI_FILE, "w")
    if not f then log("KAMUI write failed") return false end
    for i = 1, #points do
        local p = points[i]
        f:write(string.format("%s|%s|%.1f|%.1f|%.1f\n",
            (p.map ~= "" and p.map or "未标注"), p.name, p.x, p.y, p.z))
    end
    f:close()
    return true
end


local function kamuiWorldName()
    local ok, w = pcall(function() return H.GetWorld() end)
    if not ok or not w then return "" end
    local okF, full = pcall(function() return w:GetFullName() end)
    if not okF or type(full) ~= "string" then return "" end
    local path = string.match(full, "(%S+)%s*$") or ""
    if path == "" then return "" end
    local short = string.match(path, "([^/]+)$") or path
    
    local cut = string.find(short, "%.[%w_]*$")
    if cut and cut > 1 then short = string.sub(short, 1, cut - 1) end
    return short
end


local function kamuiWriteMap()
    local map = kamuiWorldName()
    if map == "" then return "" end
    if map ~= S.kamuiMap then
        S.kamuiMap = map
        local f = io.open(KAMUI_MAP_FILE, "w")
        if f then f:write(map); f:close() end
        log("KAMUI map = " .. map)
    end
    return map
end

local function kamuiPlayerLoc()
    local pawn = getPawn(getPC())
    if not pawn then return nil end
    local ok, l = pcall(function() return pawn:K2_GetActorLocation() end)
    if ok and l then return l end
    return nil
end

local function kamuiRecord(name)
    local l = kamuiPlayerLoc()
    if not l then log("KAMUI record: no pawn") return 0 end
    local pts = kamuiRead()
    local nm = tostring(name or "")
    nm = string.match(nm, "^%s*(.-)%s*$") or ""
    if nm == "" then nm = "P" .. tostring(#pts + 1) end
    local map = kamuiWriteMap()
    if map == "" then map = "未标注" end
    pts[#pts + 1] = { map = map, name = nm, x = l.X, y = l.Y, z = l.Z }
    kamuiWrite(pts)
    log(string.format("KAMUI record #%d [%s] %s %.1f,%.1f,%.1f", #pts, map, nm, l.X, l.Y, l.Z))
    return #pts
end

local function kamuiRemove(index)
    local pts = kamuiRead()
    index = math.floor(tonumber(index) or 0)
    if index < 1 or index > #pts then log("KAMUI remove: bad index " .. tostring(index)) return 0 end
    table.remove(pts, index)
    kamuiWrite(pts)
    log("KAMUI remove #" .. tostring(index) .. " left=" .. tostring(#pts))
    return #pts
end

local function kamuiTeleport(point)
    local pc = getPC()
    local pawn = getPawn(pc)
    if not pawn or not point then return false end
    local cm = getCM(pawn)
    if cm then pcall(function() cm.Velocity = { X = 0.0, Y = 0.0, Z = 0.0 } end) end
    local target = { X = point.x, Y = point.y, Z = point.z }
    local hit = {}
    local ok = pcall(function() pawn:K2_SetActorLocation(target, false, hit, false) end)
    if not ok then
        ok = pcall(function() pawn:K2_SetActorLocation(target, false, hit, true) end)
    end
    local okNow, now = pcall(function() return pawn:K2_GetActorLocation() end)
    local dist = -1.0
    if okNow and now then
        local dx, dy, dz = now.X - point.x, now.Y - point.y, now.Z - point.z
        dist = math.sqrt(dx * dx + dy * dy + dz * dz)
    end
    log(string.format("KAMUI tp %s -> %.1f,%.1f,%.1f set=%s dist=%.1f",
        tostring(point.name), point.x, point.y, point.z, tostring(ok), dist))
    return dist >= 0.0 and dist < 150.0
end

local function kamuiList()
    local pts = kamuiRead()
    for i = 1, #pts do
        local p = pts[i]
        log(string.format("KAMUI point #%d [%s] %s %.1f,%.1f,%.1f", i, p.map, p.name, p.x, p.y, p.z))
    end
    log("KAMUI total=" .. tostring(#pts))
    return #pts
end


local function toggleKamui(force, index)
    if force == false then
        if S.kamuiOn or S.kamuiSpin then log("KAMUI cancel") end
        S.kamuiOn = false
        S.kamuiSpin = false
        S.kamuiPoint = nil
        return false
    end
    local pts = kamuiRead()
    index = math.floor(tonumber(index) or 0)
    if index < 1 or index > #pts then
        log("KAMUI start failed: index " .. tostring(index) .. " total=" .. tostring(#pts))
        return false
    end
    local pm = pts[index].map or ""
    local cur = S.kamuiMap or ""
    if pm ~= "" and pm ~= "未标注" and cur ~= "" and pm ~= cur then
        log("KAMUI map mismatch: point=" .. pm .. " current=" .. cur)
        return false
    end
    if not getPawn(getPC()) then log("KAMUI start failed: no pawn") return false end
    S.kamuiPoint = pts[index]
    S.kamuiOn = true
    S.kamuiSpin = true
    S.kamuiElapsed = 0.0
    S.kamuiSpinYaw = 0.0
    S.kamuiCount = 0
    log(string.format("KAMUI spin start #%d %s %.1f,%.1f,%.1f (%.2fs)",
        index, pts[index].name, pts[index].x, pts[index].y, pts[index].z, CONFIG.KAMUI_SPIN))
    return true
end

local function kamuiMeshMatch(point)
    if not point then return false end
    local pm = point.map or ""
    local cur = S.kamuiMap or ""
    if pm == "" or pm == "未标注" or cur == "" then return true end
    if pm ~= cur then
        log("KAMUI map mismatch: point=" .. pm .. " current=" .. cur)
        return false
    end
    return true
end

local function kamuiGoTo(index)
    local pts = kamuiRead()
    index = math.floor(tonumber(index) or 0)
    if index < 1 or index > #pts then log("KAMUI goto: bad index " .. tostring(index)) return false end
    if not kamuiMeshMatch(pts[index]) then return false end
    return kamuiTeleport(pts[index])
end


local function kamuiTick(pc)
    if not S.kamuiSpin then return end
    local dt = CONFIG.TICK_MS / 1000.0
    S.kamuiElapsed = (S.kamuiElapsed or 0.0) + dt
    if pc then
        local ok, rot = pcall(function() return pc:GetControlRotation() end)
        local pitch, yaw = 0.0, 0.0
        if ok and rot then
            pitch = rot.Pitch or 0.0
            yaw = rot.Yaw or 0.0
        end
        yaw = yaw + CONFIG.KAMUI_SPIN_SPEED * dt
        pcall(function() pc:SetControlRotation({ Pitch = pitch, Yaw = yaw, Roll = 0.0 }) end)
        S.kamuiSpinYaw = yaw
        S.kamuiCount = (S.kamuiCount or 0) + 1
    end
    if S.kamuiElapsed >= CONFIG.KAMUI_SPIN then
        local point = S.kamuiPoint
        S.kamuiSpin = false
        S.kamuiOn = false
        if point then pcall(kamuiTeleport, point) end
        log(string.format("KAMUI spin stop %.2fs frames=%d", S.kamuiElapsed, S.kamuiCount or 0))
    end
end


local function toggleCamSpin(force)
    S.camSpinOn = force == nil and (not S.camSpinOn) or (force == true)
    if not S.camSpinOn then
        S.camSpinYaw = 0.0
        log("CAM SPIN OFF")
    else
        log(string.format("CAM SPIN ON %.0f deg/s", CONFIG.ROTATE_SPEED))
    end
end

local function camSpinTick(pc)
    if not S.camSpinOn or not pc then S.camSpinLast = nil return end
    local now = os.clock()
    local dt = now - (S.camSpinLast or now)
    S.camSpinLast = now
    if dt <= 0.0 or dt > 0.5 then dt = CONFIG.TICK_MS / 1000.0 end
    local ok, rot = pcall(function() return pc:GetControlRotation() end)
    local pitch, yaw = 0.0, 0.0
    if ok and rot then
        pitch = rot.Pitch or 0.0
        yaw = rot.Yaw or 0.0
    end
    yaw = yaw + CONFIG.ROTATE_SPEED * dt
    pcall(function() pc:SetControlRotation({ Pitch = pitch, Yaw = yaw, Roll = 0.0 }) end)
    S.camSpinYaw = yaw
    S.camSpinCount = (S.camSpinCount or 0) + 1
end

local function probeFeatures()
    local lines = {}
    for _, cls in ipairs(AMMO_CLASSES) do
        local list = classList(cls)
        lines[#lines + 1] = cls .. "=" .. tostring(list and #list or -1)
    end
    for _, cls in ipairs(COOLDOWN_CLASSES) do
        local list = classList(cls)
        lines[#lines + 1] = cls .. "=" .. tostring(list and #list or -1)
    end
    log("PROBE " .. table.concat(lines, " "))
    local picked = collectGunComps(8)
    local names = {}
    for _, entry in ipairs(picked) do names[#names + 1] = entry.name end
    log("PROBE GUNS " .. (#names > 0 and table.concat(names, ",") or "none"))
end





local SPEED_FIELDS = {
    "WalkSpeed",
    "AimWalkSpeed",
    "CrouchWalkSpeed",
    "SprintSpeed",
    "SlowWalkSpeed",
}

local function restoreGroundSpeed(pawn, cm)
    local sv = S.speedSaved
    if sv then
        if pawn and isValid(pawn) then
            for _, field in ipairs(SPEED_FIELDS) do
                if sv[field] ~= nil then writeNumber(pawn, field, sv[field]) end
            end
            if sv.pawnAccel then writeNumber(pawn, "MaxAcceleration", sv.pawnAccel) end
        end
        if cm and isValid(cm) then
            if sv.cmWalk then writeNumber(cm, "MaxWalkSpeed", sv.cmWalk) end
            if sv.cmCrouch then writeNumber(cm, "MaxWalkSpeedCrouched", sv.cmCrouch) end
            if sv.cmAccel then writeNumber(cm, "MaxAcceleration", sv.cmAccel) end
        end
    end
    S.speedSaved = nil
    S.speedApplied = false
    S.speedFieldCount = 0
end

local function applyGroundSpeed(pawn, cm)
    if not pawn or not cm then return end
    if not S.speedSaved then
        local sv = {}
        for _, field in ipairs(SPEED_FIELDS) do
            sv[field] = readNumber(pawn, field)
        end
        sv.pawnAccel = readNumber(pawn, "MaxAcceleration")
        sv.cmWalk = readNumber(cm, "MaxWalkSpeed")
        sv.cmCrouch = readNumber(cm, "MaxWalkSpeedCrouched")
        sv.cmAccel = readNumber(cm, "MaxAcceleration")
        S.speedSaved = sv
    end

    local sv = S.speedSaved
    local mult = CONFIG.MOVE_SPEED_MULT
    local count = 0
    for _, field in ipairs(SPEED_FIELDS) do
        local base = sv[field]
        if base and base > 0 then
            if writeNumber(pawn, field, base * mult) then count = count + 1 end
        end
    end
    S.speedFieldCount = count

    if sv.pawnAccel and sv.pawnAccel > 0 then
        writeNumber(pawn, "MaxAcceleration", sv.pawnAccel * mult)
    end
    if sv.cmAccel and sv.cmAccel > 0 then
        writeNumber(cm, "MaxAcceleration", sv.cmAccel * mult)
    end

    
    local baseWalk = math.max(sv.cmWalk or 0, sv.SprintSpeed or 0, sv.WalkSpeed or 0)
    if baseWalk <= 0 then baseWalk = 600 end
    local baseCrouch = math.max(sv.cmCrouch or 0, sv.CrouchWalkSpeed or 0)
    if baseCrouch <= 0 then baseCrouch = 150 end
    writeNumber(cm, "MaxWalkSpeed", baseWalk * mult)
    writeNumber(cm, "MaxWalkSpeedCrouched", baseCrouch * mult)
    S.speedApplied = true
end

local function toggleGroundSpeed(force)
    if force ~= nil then S.speedOn = force else S.speedOn = not S.speedOn end
    local pc = getPC()
    local pawn = getPawn(pc)
    local cm = getCM(pawn)
    if S.speedOn then
        applyGroundSpeed(pawn, cm)
        log(string.format("SPEED ON x%.2f (ground + fly; fields=%d; fly=%.0f)",
            CONFIG.MOVE_SPEED_MULT, S.speedFieldCount, flySpeed()))
    else
        restoreGroundSpeed(pawn, cm)
        log("SPEED OFF")
    end
end





local function restoreFly(pawn, cm)
    if cm and isValid(cm) then
        local sv = S.saved or {}
        pcall(function()
            if sv.maxFlySpeed then cm.MaxFlySpeed = sv.maxFlySpeed end
            if sv.maxFlyAccel then cm.MaxFlyAcceleration = sv.maxFlyAccel end
            if sv.gravity then cm.GravityScale = sv.gravity end
            if sv.brake then cm.BrakingDecelerationFlying = sv.brake end
            if sv.mode and sv.mode ~= 5 then cm:SetMovementMode(sv.mode, sv.customMode or 0) end
        end)
    end
    if pawn and isValid(pawn) then
        pcall(function() pawn:SetActorEnableCollision(true) end)
    end
    S.saved = nil
    S.applied = false
end

local function applyFly(pc, pawn, cm)
    local sv = { mode = 3, customMode = 0 }
    pcall(function() sv.mode = cm.MovementMode end)
    pcall(function() sv.customMode = cm.CustomMovementMode end)
    pcall(function() sv.gravity = cm.GravityScale end)
    if sv.mode == 5 then
        sv.mode = 3
        if sv.gravity == 0 then sv.gravity = 1.0 end
    end
    pcall(function() sv.maxFlySpeed = cm.MaxFlySpeed end)
    pcall(function() sv.maxFlyAccel = cm.MaxFlyAcceleration end)
    pcall(function() sv.brake = cm.BrakingDecelerationFlying end)
    S.saved = sv

    pcall(function() cm:SetMovementMode(5, 0) end)
    pcall(function() cm.GravityScale = 0.0 end)
    pcall(function() cm.MaxFlySpeed = flySpeed() * CONFIG.BOOST_MULT end)
    pcall(function() cm.MaxFlyAcceleration = flySpeed() * 8.0 end)
    pcall(function() cm.BrakingDecelerationFlying = 0.0 end)
    pcall(function() cm.Velocity = { X = 0, Y = 0, Z = 0 } end)
    pcall(function() pawn:SetActorEnableCollision(false) end)
    S.applied = true
    log(string.format("FLY ON mode=%s gravity=%s speed=%.0f",
        tostring(sv.mode), tostring(sv.gravity), flySpeed()))
end

local function setFly(on)
    S.on = on
    if not on then
        local pc = getPC()
        local pawn = getPawn(pc)
        restoreFly(pawn, getCM(pawn))
        log("FLY OFF")
    end
end

local function toggleFly(force)
    if force ~= nil then S.on = force else S.on = not S.on end
    if not S.on then
        setFly(false)
        return
    end
    local pc = getPC()
    local pawn = getPawn(pc)
    local cm = getCM(pawn)
    if pawn and cm then
        local okAlive, alive = pcall(function() return pawn:IsAlive() end)
        if okAlive and alive ~= false then applyFly(pc, pawn, cm) end
    else
        log("FLY ON (waiting for pawn)")
    end
end





local function restoreFireRate()
    local count = 0
    for _, item in pairs(S.weaponSaved) do
        if isValid(item.wd) and writeNumber(item.wd, "RoundsPerMinute", item.base) then
            count = count + 1
        end
    end
    S.weaponSaved = {}
    S.fireCount = 0
    return count
end

local function applyFireRate()
    if not S.fireRateOn then
        if next(S.weaponSaved) ~= nil then restoreFireRate() end
        return 0
    end
    local defs = FindAllOf("MetroWeaponDefinition")
    if not defs then return 0 end
    local count = 0
    for _, wd in pairs(defs) do
        if isValid(wd) then
            local rpm = readNumber(wd, "RoundsPerMinute")
            local okName, name = pcall(function() return wd:GetFullName() end)
            if not okName or not name or name == "" then name = tostring(wd) end
            if rpm and rpm > 0 and rpm < math.huge then
                
                if WEAPON_ORIGINAL_RPM[name] == nil then
                    WEAPON_ORIGINAL_RPM[name] = rpm
                end
                local base = WEAPON_ORIGINAL_RPM[name]
                S.weaponSaved[name] = { wd = wd, base = base }
                if writeNumber(wd, "RoundsPerMinute", base * CONFIG.FIRE_RATE_MULT) then
                    count = count + 1
                end
            end
        end
    end
    S.fireCount = count
    return count
end

local function toggleFireRate(force)
    if force ~= nil then S.fireRateOn = force else S.fireRateOn = not S.fireRateOn end
    if S.fireRateOn then
        local n = applyFireRate()
        log(string.format("FIRE RATE ON x%.2f (%d weapons)", CONFIG.FIRE_RATE_MULT, n))
    else
        local n = restoreFireRate()
        log(string.format("FIRE RATE OFF (%d restored)", n))
    end
end





local ENCOUNTER_CLASSES = {
    "MetroEncounterPoint",
    "BP_RadiationHound_C",
    "BP_EnemyPoint_sniper_boss_C",
    "BP_EnemyPoint_sentinel_C",
    "BP_EnemyPoint_flyer_C",
    "BP_Faction2_Boss_Point_C",
    "BP_EnemyPoint_flyer_boss_C",
    "BP_EnemyPoint_breacher_C",
}

local function collectEncounterPoints()
    local result, seen = {}, {}
    local function addAll(name)
        local ok, list = pcall(function() return FindAllOf(name) end)
        if not ok or not list then return end
        for _, ep in pairs(list) do
            if isValid(ep) then
                local okName, full = pcall(function() return ep:GetFullName() end)
                local okAddr, addr = pcall(function() return ep:GetAddress() end)
                local id = okAddr and tostring(addr) or tostring(ep)
                if okName and full and full:find("/Game/MetroGame/Maps/", 1, true)
                    and not full:find("Default__", 1, true) and not seen[id] then
                    seen[id] = true
                    table.insert(result, ep)
                end
            end
        end
    end
    for _, name in ipairs(ENCOUNTER_CLASSES) do addAll(name) end
    return result
end

local function encounterType(ep)
    local ok, full = pcall(function() return ep:GetFullName() end)
    local name = ok and full:lower() or ""
    if name:find("radiation", 1, true) or name:find("hound", 1, true) then
        return "rad"
    end
    if name:find("enemypoint", 1, true) or name:find("faction", 1, true)
        or name:find("creature", 1, true) or name:find("monster", 1, true) then
        return "bot"
    end
    local okId, id = pcall(function() return ep.EnemyProfileId:ToString() end)
    if okId and id and id ~= "" and id ~= "None" then return "bot" end
    return nil
end

local function needsSpawn(ep)
    local ok, actor = pcall(function() return ep.SpawnedActor end)
    if not ok or not isValid(actor) then return true end
    local okAlive, alive = pcall(function() return actor:IsAlive() end)
    if okAlive and alive == false then return true end
    local hp = readNumber(actor, "Health")
    if hp ~= nil and hp <= 0 then return true end
    return false
end

local function spawnRadiationNearPlayer()
    local pc = getPC()
    local pawn = getPawn(pc)
    local world = H.GetWorld()
    if not pawn or not world then return 0, 0 end
    local class = StaticFindObject("/Game/MetroGame/Enemies/Radiation/Blueprints/BP_RadiationHound.BP_RadiationHound_C")
    if not class then return 0, 0 end
    local loc = pawn:K2_GetActorLocation()
    local fwd = camVectors(pc)
    local dx, dy = 1.0, 0.0
    if fwd then
        local len = math.sqrt(fwd.X * fwd.X + fwd.Y * fwd.Y)
        if len > 0.01 then dx, dy = fwd.X / len, fwd.Y / len end
    end
    local spawned = 0
    for i = 1, CONFIG.RAD_BOT_BATCH do
        local side = (i % 2 == 0) and 240.0 or -240.0
        local pos = {
            X = loc.X + dx * 500.0 - dy * side,
            Y = loc.Y + dy * 500.0 + dx * side,
            Z = loc.Z - 50.0,
        }
        
        local ks = H.GetKismetSystemLibrary()
        if ks then
            local hit = {}
            local start = { X = pos.X, Y = pos.Y, Z = loc.Z + 500.0 }
            local finish = { X = pos.X, Y = pos.Y, Z = loc.Z - 30000.0 }
            local okTrace, didHit = pcall(function()
                return ks:LineTraceSingle(pawn, start, finish, 0, false, {}, 0, hit, true,
                    { R = 0, G = 0, B = 0, A = 0 }, { R = 0, G = 0, B = 0, A = 0 }, 0.0)
            end)
            if okTrace and didHit and hit.ImpactPoint then
                pos.Z = hit.ImpactPoint.Z + 100.0
            end
        end
        local okPoint, point = pcall(function()
            return world:SpawnActor(class, pos, { Pitch = 0, Yaw = 0, Roll = 0 })
        end)
        if okPoint and point then
            point.bEnabled = true
            local ok, ret = pcall(function() return point:ActivateEncounter(true) end)
            if ok and ret == true then
                spawned = spawned + 1
            else
                pcall(function() point:DestroyActor() end)
            end
        end
    end
    S.lastRadCount = spawned
    log(string.format("SPAWN rad: %d near player", spawned))
    return spawned, CONFIG.RAD_BOT_BATCH
end

local function spawnWave(wanted)
    if wanted == "rad" then return spawnRadiationNearPlayer() end
    local pc = getPC()
    local pawn = getPawn(pc)
    if not pawn then return 0, 0 end
    local okLoc, loc = pcall(function() return pawn:K2_GetActorLocation() end)
    if not okLoc then loc = nil end

    local candidates = {}
    for _, ep in ipairs(collectEncounterPoints()) do
        local kind = encounterType(ep)
        if kind == wanted and needsSpawn(ep) then
            local dist = 0.0
            if loc then
                local ok, p = pcall(function() return ep:K2_GetActorLocation() end)
                if ok and p then
                    local dx, dy, dz = p.X - loc.X, p.Y - loc.Y, p.Z - loc.Z
                    dist = math.sqrt(dx * dx + dy * dy + dz * dz)
                end
            end
            table.insert(candidates, { ep = ep, dist = dist })
        end
    end
    table.sort(candidates, function(a, b) return a.dist < b.dist end)

    local spawned = 0
    for _, item in ipairs(candidates) do
        if spawned >= CONFIG.BOT_BATCH then break end
        local ep = item.ep
        pcall(function() ep.bEnabled = true end)
        local ok, ret = pcall(function() return ep:ActivateEncounter(true) end)
        if ok and ret ~= false then spawned = spawned + 1 end
    end

    if wanted == "rad" then
        S.lastRadCount = spawned
    else
        S.lastBotCount = spawned
        S.lastBotCandidates = #candidates
    end
    log(string.format("SPAWN %s: %d/%d candidates", wanted, spawned, #candidates))
    return spawned, #candidates
end





local ESP_FILE = MOD_DIR .. "esp_data.txt"

local function objectName(obj)
    local ok, name = pcall(function() return obj:GetFullName() end)
    if ok and name and name ~= "" then return name end
    return tostring(obj)
end

local function sameObject(a, b)
    if not a or not b then return false end
    local ok1, aa = pcall(function() return a:GetAddress() end)
    local ok2, bb = pcall(function() return b:GetAddress() end)
    return ok1 and ok2 and aa == bb
end

local function restoreNoRecoil()
    local count = 0
    for _, item in pairs(S.recoilSaved) do
        if isValid(item.wd) and writeNumber(item.wd, "FactionRecoilMultiplier", item.base) then
            count = count + 1
        end
    end
    S.recoilSaved = {}
    S.recoilCount = 0
    return count
end

local function applyNoRecoil()
    if not S.noRecoilOn then
        if next(S.recoilSaved) ~= nil then restoreNoRecoil() end
        return 0
    end
    local defs = FindAllOf("MetroWeaponDefinition")
    if not defs then return 0 end
    local count = 0
    for _, wd in pairs(defs) do
        if isValid(wd) then
            local value = readNumber(wd, "FactionRecoilMultiplier")
            if value ~= nil and value == value and value < math.huge then
                local name = objectName(wd)
                if WEAPON_ORIGINAL_RECOIL[name] == nil then
                    WEAPON_ORIGINAL_RECOIL[name] = value
                end
                local base = WEAPON_ORIGINAL_RECOIL[name]
                S.recoilSaved[name] = { wd = wd, base = base }
                if writeNumber(wd, "FactionRecoilMultiplier", 0.0) then count = count + 1 end
            end
        end
    end
    S.recoilCount = count
    return count
end

local function toggleNoRecoil(force)
    S.noRecoilOn = force == nil and (not S.noRecoilOn) or (force == true)
    if S.noRecoilOn then
        applyNoRecoil()
    else
        restoreNoRecoil()
    end
    log(string.format("NO RECOIL %s (%d)", S.noRecoilOn and "ON" or "OFF", S.recoilCount))
end

local function enemyAlive(enemy)
    if not isValid(enemy) then return false end
    local ok, alive = pcall(function() return enemy:IsAlive() end)
    if ok and alive == true then return true end
    local hp = readNumber(enemy, "Health")
    return hp ~= nil and hp > 0
end


local AIM_SOCKETS = {
    HEAD = { "head", "Head" },
    CHEST = { "spine_03", "spine_02", "chest", "Chest" },
    PELVIS = { "pelvis", "Pelvis", "root" },
}
local AIM_OFFSETS = { HEAD = 95.0, CHEST = 60.0, PELVIS = 30.0 }

local function getAimPoint(enemy)
    local pos = enemy:K2_GetActorLocation()
    local part = AIM_OFFSETS[CONFIG.AIM_PART] and CONFIG.AIM_PART or "HEAD"
    local mesh = nil
    pcall(function() mesh = enemy.Mesh end)
    if isValid(mesh) then
        for _, socket in ipairs(AIM_SOCKETS[part]) do
            local ok, exists = pcall(function() return mesh:DoesSocketExist(FName(socket)) end)
            if ok and exists == true then
                local okPos, point = pcall(function() return mesh:GetSocketLocation(FName(socket)) end)
                if okPos and point and point.X == point.X and point.Y == point.Y and point.Z == point.Z then
                    return point
                end
            end
        end
    end
    return { X = pos.X, Y = pos.Y, Z = pos.Z + AIM_OFFSETS[part] }
end


local function hasAimLineOfSight(pc, pawn, enemy, point)
    local cam = pc.PlayerCameraManager
    local ks = H.GetKismetSystemLibrary()
    if not isValid(cam) or not isValid(ks) then return false end
    local origin = cam:GetCameraLocation()
    local hit = {}
    local ok, didHit = pcall(function()
        return ks:LineTraceSingle(pawn, origin, point, 0, false, { pawn, enemy }, 0, hit, true,
            { R = 0, G = 0, B = 0, A = 0 }, { R = 0, G = 0, B = 0, A = 0 }, 0.0)
    end)
    if not ok then
        if not S.aimTraceWarned then
            S.aimTraceWarned = true
            log("Aim visibility trace error: " .. tostring(didHit))
        end
        return false
    end
    S.aimTraceCount = S.aimTraceCount + 1
    if didHit == true then
        S.aimBlockedCount = S.aimBlockedCount + 1
        return false
    end
    return true
end

local function findAimTarget(pc, enemies)
    if not pc or not S.aimOn then return nil end
    local pawn = getPawn(pc)
    local cam = pc.PlayerCameraManager
    if not pawn or not isValid(cam) then return nil end
    local fwd = camVectors(pc)
    if not fwd then return nil end
    local origin = cam:GetCameraLocation()
    local cosLimit = math.cos(math.rad(clamp(CONFIG.AIM_FOV_DEG, 1.0, 180.0)))
    local candidates = {}
    for _, enemy in pairs(enemies or {}) do
        if enemyAlive(enemy) then
            local pos = enemy:K2_GetActorLocation()
            local roughDist = math.sqrt((pos.X - origin.X)^2 + (pos.Y - origin.Y)^2 + (pos.Z - origin.Z)^2)
            if roughDist <= CONFIG.AIM_RANGE + 150.0 then
                local point = getAimPoint(enemy)
                local dx, dy, dz = point.X - origin.X, point.Y - origin.Y, point.Z - origin.Z
                local dist = math.sqrt(dx * dx + dy * dy + dz * dz)
                if dist > 1.0 and dist <= CONFIG.AIM_RANGE then
                    local dot = (dx * fwd.X + dy * fwd.Y + dz * fwd.Z) / dist
                    if dot >= cosLimit then
                        local score = (1.0 - dot) * 100000.0 + dist * 0.001
                        candidates[#candidates + 1] = { enemy = enemy, point = point, score = score }
                    end
                end
            end
        end
    end
    table.sort(candidates, function(a, b) return a.score < b.score end)
    
    for i = 1, math.min(8, #candidates) do
        local candidate = candidates[i]
        if hasAimLineOfSight(pc, pawn, candidate.enemy, candidate.point) then
            return candidate.enemy
        end
    end
    return nil
end

local function aimTick()
    if not S.aimOn then return end
    local pc = getPC()
    local pawn = getPawn(pc)
    local target = S.aimTarget
    if not pc or not pawn or not enemyAlive(target) then
        S.aimTarget = nil
        return
    end
    local cam = pc.PlayerCameraManager
    if not isValid(cam) then return end
    local ok, err = pcall(function()
        local origin = cam:GetCameraLocation()
        local point = getAimPoint(target)
        local km = H.GetKismetMathLibrary()
        local current = pc:GetControlRotation()
        local desired = km:FindLookAtRotation(origin, point)
        local delta = km:NormalizedDeltaRotator(desired, current)
        local alpha = clamp(CONFIG.AIM_SMOOTH / 30.0, 0.033, 1.0)
        
        pc:SetControlRotation({
            pitch = (current.pitch or current.Pitch or 0.0) + (delta.pitch or delta.Pitch or 0.0) * alpha,
            Yaw = current.Yaw + delta.Yaw * alpha,
            Roll = 0.0,
        })
        S.aimCount = S.aimCount + 1
    end)
    if not ok then
        S.aimTarget = nil
        if not S.aimWarned then
            S.aimWarned = true
            log("Aim error: " .. tostring(err))
        end
    end
end

local function toggleAim(force)
    S.aimOn = force == nil and (not S.aimOn) or (force == true)
    if not S.aimOn then S.aimTarget = nil end
    log(string.format("AIMBOT %s part=%s range=%.0fm fov=%.0f smooth=%.1f",
        S.aimOn and "ON" or "OFF", CONFIG.AIM_PART, CONFIG.AIM_RANGE / 100.0,
        CONFIG.AIM_FOV_DEG, CONFIG.AIM_SMOOTH))
end

local function writeEsp(lines)
    local file = io.open(ESP_FILE, "w")
    if not file then return false end
    file:write(table.concat(lines, "\n"), "\nEND\n")
    file:close()
    return true
end

local function clearEsp()
    if S.espDirty or S.espSignature ~= nil then writeEsp({ "MESP1" }) end
    S.espCount = 0
    S.espDirty = false
    S.espSignature = nil
end

local function project(pc, world)
    local screen = { X = 0.0, Y = 0.0 }
    local ok, visible = pcall(function() return pc:ProjectWorldLocationToScreen(world, screen, false) end)
    if ok and visible == true and screen.X == screen.X and screen.Y == screen.Y then
        return screen
    end
    return nil
end

local function ensureEspDisplay(pc)
    if S.espDisplayConfigured or not pc then return end
    
    pcall(function()
        H.GetKismetSystemLibrary():ExecuteConsoleCommand(H.GetWorld(), "r.FullscreenMode 1", pc)
    end)
    S.espDisplayConfigured = true
end

local function espTick()
    local pc = getPC()
    local pawn = getPawn(pc)
    if not pc or not pawn then
        S.aimTarget = nil
        if S.espDirty then clearEsp() end
        return
    end
    if not S.espOn and not S.aimOn then
        S.aimTarget = nil
        if S.espDirty then clearEsp() end
        return
    end

    
    local origin = pawn:K2_GetActorLocation()
    local candidates = {}
    local warned = 0
    local enemies = FindAllOf("MetroRaidEnemy")
    for _, enemy in pairs(enemies or {}) do
        if enemyAlive(enemy) then
            local pos = enemy:K2_GetActorLocation()
            local dx, dy, dz = pos.X - origin.X, pos.Y - origin.Y, pos.Z - origin.Z
            local dist = math.sqrt(dx * dx + dy * dy + dz * dz)
            if S.espOn and dist <= CONFIG.ESP_MAX_DISTANCE then
                candidates[#candidates + 1] = { enemy = enemy, pos = pos, dist = dist }
            end
            
            if CONFIG.ESP_WARN ~= 0 and warned == 0 and dist <= 6000.0 and dist > 50.0 then
                local okFwd, fwd = pcall(function() return enemy:GetActorForwardVector() end)
                if okFwd and fwd then
                    local len = math.sqrt(dx * dx + dy * dy + dz * dz)
                    if len > 0.001 then
                        local dot = (fwd.X * dx + fwd.Y * dy + fwd.Z * dz) / len
                        if dot > 0.985 then warned = 1 end
                    end
                end
            end
        end
    end
    S.aimWarned = warned == 1
    S.aimTarget = S.aimOn and findAimTarget(pc, enemies) or nil

    if not S.espOn then
        if S.espDirty then clearEsp() end
        return
    end
    ensureEspDisplay(pc)
    table.sort(candidates, function(a, b) return a.dist < b.dist end)
    local lines = { string.format("MESP2|box=%d|hp=%d|dist=%d|warn=%d",
        CONFIG.ESP_BOX ~= 0 and 1 or 0, CONFIG.ESP_HP ~= 0 and 1 or 0,
        CONFIG.ESP_DIST ~= 0 and 1 or 0, (CONFIG.ESP_WARN ~= 0 and S.aimWarned) and 1 or 0) }
    local count = 0
    for i = 1, math.min(24, #candidates) do
        local item = candidates[i]
        local enemy, pos, dist = item.enemy, item.pos, item.dist
        local feet = project(pc, pos)
        local head = project(pc, { X = pos.X, Y = pos.Y, Z = pos.Z + 100.0 })
        if feet and head then
            local top = math.min(feet.Y, head.Y)
            local bottom = math.max(feet.Y, head.Y)
            local height = math.max(8.0, bottom - top)
            local width = math.max(5.0, height * 0.44)
            local centerX = (feet.X + head.X) * 0.5
            local hp = readNumber(enemy, "Health") or 0.0
            local maxHp = readNumber(enemy, "MaxHealth") or 0.0
            local isTarget = sameObject(enemy, S.aimTarget) and 1 or 0
            local okRad, radValue = pcall(function() return enemy.bRadiationCreature end)
            local radiation = okRad and radValue == true and 1 or 0
            lines[#lines + 1] = string.format("%.1f|%.1f|%.1f|%.1f|%.1f|%.1f|%.0f|%d|%d",
                centerX - width * 0.5, top, width, height, hp, maxHp, dist / 100.0, isTarget, radiation)
            count = count + 1
        end
    end

    local signature = table.concat(lines, "\n")
    if signature ~= S.espSignature then
        if writeEsp(lines) then S.espSignature = signature end
    end
    S.espCount = count
    S.espDirty = true
end

local function toggleEsp(force)
    S.espOn = force == nil and (not S.espOn) or (force == true)
    if S.espOn then
        S.espDisplayConfigured = false
        ensureEspDisplay(getPC())
    else
        clearEsp()
        S.espDisplayConfigured = false
    end
    log(string.format("ESP %s range=%.0fm", S.espOn and "ON" or "OFF", CONFIG.ESP_MAX_DISTANCE / 100.0))
end


local shakeHook1 = { pcall(RegisterHook, "/Script/Engine.PlayerController:ClientStartCameraShake",
    function(context, Shake, Scale, PlaySpace, UserPlaySpaceRot)
        if S.noRecoilOn then pcall(function() Scale:set(0.0) end) end
    end) }
local shakeHook2 = { pcall(RegisterHook, "/Script/Engine.PlayerController:ClientStartCameraShakeFromSource",
    function(context, Shake, SourceComponent, Scale, PlaySpace, UserPlaySpaceRot)
        if S.noRecoilOn then pcall(function() Scale:set(0.0) end) end
    end) }
log("Camera shake hooks " .. tostring(shakeHook1[1]) .. " / " .. tostring(shakeHook2[1]))









local function dropStaleCaches(reason)
    log(string.format("CACHE drop (%s) guns=%d rot=%s",
        tostring(reason), #S.gunSoulComps, tostring(S.rotTargets ~= nil)))
    S.gunSoulComps = {}
    S.gunSoulCount = 0
    S.gunSoulNames = {}
    S.gunSoulHit = nil
    S.gunSoulRetry = 29          
    S.rotTargets = nil
    S.rotRefresh = 0
    S.rotTag = nil
    S.aimTarget = nil
    S.aimWarned = false
    S.jumpSaved = nil
    S.jumpComp = nil
    S.danceHold = 0
    S.speedSaved = nil
    S.speedApplied = false
    S.applied = false
    S.danceMoveCount = 0
    S.modelApplied = false
    S.modelOriginal = nil
end









local function danceAnims(pawn)
    if S.danceAnims and S.danceAnimsPawn == S.pawnName then return S.danceAnims end
    S.danceAnims = {}
    S.danceAnimsPawn = S.pawnName
    local okL, list = pcall(collectPawnMeshes, pawn)
    if not okL or type(list) ~= "table" then return S.danceAnims end
    for _, rec in ipairs(list) do
        local ok, ai = pcall(function() return rec.comp:GetAnimInstance() end)
        if ok and isValid(ai) then
            S.danceAnims[#S.danceAnims + 1] = { key = rec.key, ai = ai }
        end
    end
    return S.danceAnims
end

local function currentMontage(ai)
    local ok, mo = pcall(function() return ai:GetCurrentActiveMontage() end)
    if not ok or not isValid(mo) then return nil, nil end
    local ok2, nm = pcall(function() return mo:GetFullName() end)
    if not ok2 or type(nm) ~= "string" then return mo, nil end
    return mo, nm
end

local function looksLikeDance(nm)
    if not nm then return false end
    local low = nm:lower()
    return low:find("dance", 1, true) or low:find("emote", 1, true)
        or low:find("groove", 1, true) or low:find("taunt", 1, true)
        or low:find("celebrat", 1, true)
end

local function playDanceMontage(ai)
    local mo = S.danceMontage
    if not mo then return false end
    local ok = pcall(function() return ai:Montage_Play(mo, 1.0, 0.0, 0.0, true) end)
    if ok then return true end
    local ok2 = pcall(function() return ai:Montage_Play(mo, 1.0) end)
    return ok2
end

local function danceAnimTick(pc, pawn)
    if not isValid(pawn) then return end
    local anims = danceAnims(pawn)
    if not S.skyProbe3 then
        S.skyProbe3 = true
        local function nmOf(o)
            local ok, n = pcall(function() return o:GetFullName() end)
            if ok then return n end
            return "?"
        end
        local okA, acts = pcall(FindAllOf, "Actor")
        log("SKY3 Actor ok=" .. tostring(okA) .. " n=" .. (okA and #acts or -1))
        if okA and type(acts) == "table" then
            local hit = 0
            for _, a in ipairs(acts) do
                local okC, cls = pcall(function() return a:GetClass() end)
                local cn = okC and nmOf(cls) or "?"
                local low = cn:lower()
                local an = nmOf(a)
                if low:find("sky") or low:find("weather") or low:find("sphere") or low:find("atmo") then
                    hit = hit + 1
                    if hit <= 20 then log("SKY3 act " .. an .. " | cls=" .. cn) end
                end
            end
            log("SKY3 acthit=" .. hit)
        end
    end
    if not S.skyProbe2 then
        S.skyProbe2 = true
        local function nmOf(o)
            local ok, n = pcall(function() return o:GetFullName() end)
            if ok then return n end
            return "?"
        end
        local okM, meshes = pcall(FindAllOf, "StaticMesh")
        log("SKY2 StaticMesh ok=" .. tostring(okM) .. " n=" .. (okM and #meshes or -1))
        if okM and type(meshes) == "table" then
            local hit = 0
            for _, m in ipairs(meshes) do
                local low = nmOf(m):lower()
                if low:find("sky") or low:find("dome") or low:find("sphere") or low:find("cloud") then
                    hit = hit + 1
                    if hit <= 25 then log("SKY2 mesh " .. nmOf(m)) end
                end
            end
            log("SKY2 meshhit=" .. hit)
        end
        local okMat, mats = pcall(FindAllOf, "Material")
        log("SKY2 Material ok=" .. tostring(okMat) .. " n=" .. (okMat and #mats or -1))
        if okMat and type(mats) == "table" then
            local hit2 = 0
            for _, mm in ipairs(mats) do
                local low = nmOf(mm):lower()
                if low:find("sky") or low:find("cloud") or low:find("dome") then
                    hit2 = hit2 + 1
                    if hit2 <= 25 then log("SKY2 mat " .. nmOf(mm)) end
                end
            end
            log("SKY2 mathit=" .. hit2)
        end
    end


    if #anims == 0 then return end
    local kf = (keyDown(pc, "W") and 1 or 0) - (keyDown(pc, "S") and 1 or 0)
    local kr = (keyDown(pc, "D") and 1 or 0) - (keyDown(pc, "A") and 1 or 0)
    local pressing = (kf ~= 0 or kr ~= 0)
    S.animSeenNames = S.animSeenNames or {}
    for _, rec in ipairs(anims) do
        local mo, nm = currentMontage(rec.ai)
        
        if nm and S.animSeenNames[rec.key] ~= nm then
            S.animSeenNames[rec.key] = nm
            log("ANIM " .. tostring(rec.key) .. " -> " .. nm)
        end
        if mo and looksLikeDance(nm) then
            if S.danceMontageName ~= nm then
                S.danceMontage = mo
                S.danceMontageName = nm
                S.danceAI = rec.ai
                log("DANCE clip = " .. nm)
            end
            S.danceSeenAt = os.clock()
        end
    end

    if not S.danceMontage or not S.danceAI then return end
    if not pressing then return end
    local mo2, nm2 = currentMontage(S.danceAI)
    if nm2 and S.danceMontageName == nm2 then return end
    local now = os.clock()
    if S.danceReplayAt and (now - S.danceReplayAt) < 0.25 then return end
    S.danceReplayAt = now
    if playDanceMontage(S.danceAI) then
        S.danceReplayCount = (S.danceReplayCount or 0) + 1
        if S.danceReplayCount == 1 or S.danceReplayCount % 8 == 0 then
            log(string.format("DANCE replay n=%d montage=%s", S.danceReplayCount, tostring(S.danceMontageName)))
        end
    end
end

local function gamePaused()
    if S.pauseGS == nil then
        local ok, gs = pcall(StaticFindObject, "/Script/Engine.Default__GameplayStatics")
        S.pauseGS = (ok and gs) and gs or false
    end
    if not S.pauseGS then return false end
    local okw, w = pcall(function() return H.GetWorld() end)
    if not okw or not w then return false end
    local ok, v = pcall(function() return S.pauseGS:IsGamePaused(w) end)
    if not ok then
        S.pauseGS = false
        return false
    end
    return v == true
end

local function tick()
    local pc = getPC()
    local pawn = getPawn(pc)
    local cm = getCM(pawn)
    
    local pname = nil
    if pawn then
        local okn, nm = pcall(function() return pawn:GetFullName() end)
        if okn then pname = nm end
    end
    if pname ~= S.pawnName then
        if S.pawnName ~= nil or #S.gunSoulComps > 0 or S.rotTargets ~= nil then
            dropStaleCaches(pname and ("pawn -> " .. pname) or "pawn gone")
        end
        S.pawnName = pname
    end
    pcall(kamuiWriteMap)
    
    
    local paused = gamePaused()
    S.paused = paused
    if paused then
        if S.autoRotateOn and S.rotStart and S.rotYaw then
            local sp = (CONFIG.ROTATE_SPEED and CONFIG.ROTATE_SPEED > 0) and CONFIG.ROTATE_SPEED or 90
            S.rotStart = os.clock() - S.rotYaw / sp
        end
        return
    end
    
    if pc then pcall(camSpinTick, pc) end
    
    if S.autoRotateOn then
        if S.rotPawn == nil or S.rotPawnName ~= pname then
            rotBuild(pawn)
            S.rotPawnName = pname
            S.rotStart = os.clock()
            log(string.format("AUTO ROTATE bind pawn base=%.1f", S.rotBaseYaw or 0.0))
        end
        installRotHook()
        local now = os.clock()
        local elapsed = now - (S.rotStart or now)
        S.rotYaw = (elapsed * CONFIG.ROTATE_SPEED) % 360.0
        if rotApply(((S.rotBaseYaw or 0.0) + S.rotYaw) % 360.0) > 0 then
            S.rotateCount = (S.rotateCount or 0) + 1
            if S.rotateCount == 1 or S.rotateCount % 300 == 0 then
                local okA, r = pcall(function() return pawn:K2_GetActorRotation() end)
                log(string.format("AUTO ROT angle=%.1f actorYaw=%.1f", S.rotYaw, (okA and r and r.Yaw) or -1.0))
            end
        end
    elseif S.rotPawn then
        
        rotRelease()
        S.rotHooked = false
        S.rotTried = false
        log("AUTO ROTATE released")
    end

    
    S.flyNow = S.on
    if S.on and S.flyPeekOnly then
        local okLean, amount = pcall(function() return pawn:GetLeanAmount() end)
        S.flyNow = (okLean and type(amount) == "number" and math.abs(amount) > 0.05) or false
    end
    if S.danceMoveOn and not S.flyNow then pcall(applyDanceMove, pc, pawn) end
    if S.danceMoveOn then pcall(danceAnimTick, pc, pawn) end

    if not pawn or not cm then
        S.applied = false
        S.saved = nil
        S.speedApplied = false
        S.speedSaved = nil
        return
    end

    local okAlive, alive = pcall(function() return pawn:IsAlive() end)
    if okAlive and alive == false then
        if S.applied then setFly(false) end
        if S.speedApplied then restoreGroundSpeed(pawn, cm) end
        return
    end

    
    pcall(godTopUp, pawn)
    pcall(probeHealth, pawn)
    pcall(kamuiTick, pc)
    S.kamuiMapTick = (S.kamuiMapTick or 0) + 1
    if S.kamuiMapTick % 120 == 0 then pcall(kamuiWriteMap) end

    if S.speedOn then
        applyGroundSpeed(pawn, cm)
    elseif S.speedApplied then
        restoreGroundSpeed(pawn, cm)
    end

    if S.multiJumpOn then
        applyMultiJump(pawn)
    elseif S.jumpSaved ~= nil then
        restoreMultiJump(pawn)
    end

    if S.ammoOn then
        S.ammoTick = (S.ammoTick or 0) + 1
        if S.ammoTick % 12 == 0 then pcall(applyInfiniteAmmo) end
    end
    if S.cooldownOn then
        S.cdTick = (S.cdTick or 0) + 1
        if S.cdTick % 6 == 0 then pcall(applyNoCooldown) end
    end
    if S.gunSoulOn then pcall(applyGunSoul, pawn) end

    if not S.peekOn and not S.flyPeekOnly then suppressLean(pawn) end

    
    local active = S.flyNow
    S.flyActive = active

    if not active then
        if S.applied then restoreFly(pawn, cm) end
        return
    end
    if not S.applied then applyFly(pc, pawn, cm) end

    local okm, mode = pcall(function() return cm.MovementMode end)
    if okm and mode ~= 5 then pcall(function() cm:SetMovementMode(5, 0) end) end
    pcall(function() cm.GravityScale = 0.0 end)
    pcall(function() pawn:SetActorEnableCollision(false) end)

    local fwd, right = camVectors(pc)
    if not fwd then return end

    local kf = (keyDown(pc, "W") and 1 or 0) - (keyDown(pc, "S") and 1 or 0)
    local kr = (keyDown(pc, "D") and 1 or 0) - (keyDown(pc, "A") and 1 or 0)
    local kv = (keyDown(pc, "SpaceBar") and 1 or 0) - (keyDown(pc, "LeftControl") and 1 or 0) + S.flyVert
    local boost = keyDown(pc, "LeftShift") and CONFIG.BOOST_MULT or 1.0

    local vx = fwd.X * kf + right.X * kr
    local vy = fwd.Y * kf + right.Y * kr
    local vz = fwd.Z * kf
    local len = math.sqrt(vx * vx + vy * vy + vz * vz)
    local speed = flySpeed() * boost
    pcall(function() cm.MaxFlySpeed = flySpeed() * CONFIG.BOOST_MULT end)
    if len > 0.0001 then
        vx, vy, vz = vx / len * speed, vy / len * speed, vz / len * speed
    else
        vx, vy, vz = 0.0, 0.0, 0.0
    end
    vz = vz + kv * speed
    pcall(function() cm.Velocity = { X = vx, Y = vy, Z = vz } end)
end





local UI = {
    visible = false,
    buttons = {},
    mx = 0.0,
    my = 0.0,
    mouseDown = false,
    disabledPawn = nil,
    drawError = false,
}

local COLORS = {
    bg = { R = 0.025, G = 0.035, B = 0.05, A = 0.92 },
    title = { R = 0.08, G = 0.16, B = 0.24, A = 0.98 },
    button = { R = 0.12, G = 0.16, B = 0.21, A = 0.98 },
    hover = { R = 0.18, G = 0.25, B = 0.32, A = 1.0 },
    on = { R = 0.05, G = 0.42, B = 0.22, A = 1.0 },
    off = { R = 0.32, G = 0.10, B = 0.10, A = 1.0 },
    white = { R = 1, G = 1, B = 1, A = 1 },
    muted = { R = 0.65, G = 0.72, B = 0.78, A = 1 },
}

local function inside(x, y, w, h)
    return UI.mx >= x and UI.mx <= x + w and UI.my >= y and UI.my <= y + h
end

local function drawUI(hud)
    if not UI.visible then return end
    UI.buttons = {}
    local x, y, w, h = 36, 36, 560, 500
    hud:DrawRect(COLORS.bg, x, y, w, h)
    hud:DrawRect(COLORS.title, x, y, w, 44)
    hud:DrawText("METRO TEST PANEL   [O] Close", COLORS.white, x + 16, y + 11, nil, 1.35, false)

    local function text(s, tx, ty, scale)
        hud:DrawText(s, COLORS.white, tx, ty, nil, scale or 1.0, false)
    end
    local function button(tx, ty, tw, th, label, action, active)
        local color = active == true and COLORS.on or active == false and COLORS.off or COLORS.button
        if inside(tx, ty, tw, th) then color = COLORS.hover end
        hud:DrawRect(color, tx, ty, tw, th)
        hud:DrawText(label, COLORS.white, tx + 10, ty + 9, nil, 1.0, false)
        table.insert(UI.buttons, { x = tx, y = ty, w = tw, h = th, action = action })
    end

    local ry = y + 60
    button(x + 16, ry, 250, 36, "Fly: " .. (S.on and "ON" or "OFF") .. "   [Q/E]", function() toggleFly() end, S.on)
    text("WASD / Space / Ctrl / Shift", x + 282, ry + 10, 0.9)

    ry = ry + 46
    button(x + 16, ry, 250, 36, "Move Speed: " .. (S.speedOn and "ON" or "OFF") .. "  [P]", function() toggleGroundSpeed() end, S.speedOn)
    button(x + 282, ry, 42, 36, "-", function()
        CONFIG.MOVE_SPEED_MULT = clamp(CONFIG.MOVE_SPEED_MULT - 0.5, 1.0, 20.0)
    end)
    text(string.format("x%.2f", CONFIG.MOVE_SPEED_MULT), x + 340, ry + 10, 1.0)
    button(x + 410, ry, 42, 36, "+", function()
        CONFIG.MOVE_SPEED_MULT = clamp(CONFIG.MOVE_SPEED_MULT + 0.5, 1.0, 20.0)
    end)
    text("fields=" .. tostring(S.speedFieldCount), x + 466, ry + 11, 0.8)

    ry = ry + 46
    text("Fly Speed", x + 22, ry + 10, 1.0)
    button(x + 130, ry, 46, 36, "-", function()
        CONFIG.FLY_SPEED = clamp(CONFIG.FLY_SPEED - 500.0, 500.0, 30000.0)
    end)
    text(string.format("%.0f cm/s", CONFIG.FLY_SPEED), x + 198, ry + 10, 1.0)
    button(x + 330, ry, 46, 36, "+", function()
        CONFIG.FLY_SPEED = clamp(CONFIG.FLY_SPEED + 500.0, 500.0, 30000.0)
    end)

    ry = ry + 50
    button(x + 16, ry, 250, 36, "Bot Respawn: " .. (S.botsOn and "ON" or "OFF"), function()
        S.botsOn = not S.botsOn
        S.botWait = CONFIG.BOT_INTERVAL
        log("BOT RESPAWN " .. (S.botsOn and "ON" or "OFF"))
    end, S.botsOn)
    button(x + 282, ry, 42, 36, "-", function()
        CONFIG.BOT_INTERVAL = clamp(CONFIG.BOT_INTERVAL - 0.5, 0.5, 30.0)
    end)
    text(string.format("%.1fs", CONFIG.BOT_INTERVAL), x + 340, ry + 10, 1.0)
    button(x + 410, ry, 42, 36, "+", function()
        CONFIG.BOT_INTERVAL = clamp(CONFIG.BOT_INTERVAL + 0.5, 0.5, 30.0)
    end)

    ry = ry + 46
    button(x + 16, ry, 250, 36, "Radiation Bots: " .. (S.radBotsOn and "ON" or "OFF"), function()
        S.radBotsOn = not S.radBotsOn
        S.radBotWait = CONFIG.BOT_INTERVAL
        log("RADIATION BOTS " .. (S.radBotsOn and "ON" or "OFF"))
    end, S.radBotsOn)
    text("last=" .. tostring(S.lastRadCount), x + 282, ry + 10, 0.9)

    ry = ry + 46
    button(x + 16, ry, 250, 36, "Fire Rate: " .. (S.fireRateOn and "ON" or "OFF"), function() toggleFireRate() end, S.fireRateOn)
    button(x + 282, ry, 42, 36, "-", function()
        CONFIG.FIRE_RATE_MULT = clamp(CONFIG.FIRE_RATE_MULT - 0.25, 0.25, 10.0)
        applyFireRate()
    end)
    text(string.format("x%.2f", CONFIG.FIRE_RATE_MULT), x + 340, ry + 10, 1.0)
    button(x + 410, ry, 42, 36, "+", function()
        CONFIG.FIRE_RATE_MULT = clamp(CONFIG.FIRE_RATE_MULT + 0.25, 0.25, 10.0)
        applyFireRate()
    end)
    text("guns=" .. tostring(S.fireCount), x + 466, ry + 11, 0.8)

    ry = ry + 48
    button(x + 16, ry, 250, 38, "Spawn One Wave Now", function()
        spawnWave("bot")
        if S.radBotsOn then spawnWave("rad") end
    end)
    text(string.format("last=%d candidates=%d", S.lastBotCount, S.lastBotCandidates), x + 282, ry + 11, 0.9)

    ry = ry + 48
    button(x + 16, ry, 160, 34, "Reset Features", function()
        setFly(false)
        toggleGroundSpeed(false)
        S.botsOn = false
        S.radBotsOn = false
        toggleFireRate(false)
    end)
    button(x + 190, ry, 160, 34, "Close [O]", function() UI.visible = false end)

    hud:DrawText("Single-player testing only", COLORS.muted, x + 16, y + h - 25, nil, 0.85, false)
end

local function uiTick()
    local pc = getPC()
    if not pc then return end

    pcall(function() pc.bShowMouseCursor = UI.visible end)
    pcall(function() pc:SetIgnoreLookInput(UI.visible) end)

    local pawn = getPawn(pc)
    if UI.disabledPawn and UI.disabledPawn ~= pawn then
        local old = UI.disabledPawn
        UI.disabledPawn = nil
        if isValid(old) then pcall(function() old:EnableInput(pc) end) end
    end
    if UI.visible and pawn and pawn ~= UI.disabledPawn then
        local okAlive, alive = pcall(function() return pawn:IsAlive() end)
        if okAlive and alive ~= false then
            if pcall(function() pawn:DisableInput(pc) end) then UI.disabledPawn = pawn end
        end
    elseif not UI.visible and UI.disabledPawn then
        local old = UI.disabledPawn
        UI.disabledPawn = nil
        if isValid(old) then pcall(function() old:EnableInput(pc) end) end
    end

    if not UI.visible then return end
    local ok, a, b, c = pcall(function() return pc:GetMousePosition() end)
    if ok then
        if type(a) == "number" and type(b) == "number" then
            UI.mx, UI.my = a, b
        elseif type(b) == "number" and type(c) == "number" then
            UI.mx, UI.my = b, c
        end
    end

    local down = keyDown(pc, "LeftMouseButton")
    if down and not UI.mouseDown then
        for _, btn in ipairs(UI.buttons) do
            if inside(btn.x, btn.y, btn.w, btn.h) then
                local okAction, err = pcall(btn.action)
                if not okAction then log("UI action error: " .. tostring(err)) end
                break
            end
        end
    end
    UI.mouseDown = down
end



local okDanceHook, danceHookErr = pcall(function()
    RegisterHook("/Script/Engine.Character:PlayAnimMontage", function(self, montage, rate, startPos)
        local m = montage
        local okg, mg = pcall(function() return m:get() end)
        if okg and mg then m = mg end
        local okn, nm = pcall(function() return m:GetFullName() end)
        if okn and type(nm) == "string" and looksLikeDance(nm) then
            if S.danceMontageName ~= nm then
                S.danceMontage = m
                S.danceMontageName = nm
                log("DANCE clip = " .. nm)
            end
        end
    end)
end)
if not okDanceHook then log("PlayAnimMontage hook failed: " .. tostring(danceHookErr)) end

local okHud, hudErr = pcall(function()
    RegisterHook("/Script/Engine.HUD:ReceiveDrawHUD", function(self)
        local hud = self:get()
        
        if S.autoRotateOn and S.rotPawn then
            pcall(rotApply, ((S.rotBaseYaw or 0.0) + (S.rotYaw or 0.0)) % 360.0)
        end
        local ok, err = pcall(drawUI, hud)
        if not ok and not UI.drawError then
            UI.drawError = true
            log("HUD draw error: " .. tostring(err))
        end
    end)
end)
if not okHud then log("HUD hook failed: " .. tostring(hudErr)) end





local function status()
    pcall(kamuiWriteMap)
    local pc = getPC()
    local pawn = getPawn(pc)
    local cm = getCM(pawn)
    local loc = nil
    if pawn then
        local ok, l = pcall(function() return pawn:K2_GetActorLocation() end)
        if ok then loc = l end
    end
    local walk = readNumber(pawn, "WalkSpeed")
    local sprint = readNumber(pawn, "SprintSpeed")
    local mode = readNumber(cm, "MovementMode")
    local gravity = readNumber(cm, "GravityScale")
    local jumpCurrent = readNumber(pawn, "JumpCurrentCount")
    log(string.format("status fly=%s speed=%s x%.2f fields=%d walk=%s sprint=%s bots=%s rad=%s fire=%s x%.2f guns=%d norecoil=%s recoil=%d jump=%s jcount=%d jcurrent=%s aim=%s apart=%s arange=%.0f afov=%.0f asmooth=%.1f aims=%d atrace=%d ablocked=%d esp=%s boxes=%d ui=%s mode=%s gravity=%s loc=%s,%s,%s rot=%s rspeed=%.0f rotc=%d rotyaw=%.0f peek=%s lean=%d fv=%d fpeek=%s fact=%s model=%s mname=%s dmove=%s dmc=%d ammo=%s ammc=%d cd=%s cdc=%d gs=%s gsc=%d warn=%s god=%s kam=%s cspin=%s map=%s",
        tostring(S.on), tostring(S.speedOn), CONFIG.MOVE_SPEED_MULT, S.speedFieldCount,
        tostring(walk), tostring(sprint), tostring(S.botsOn), tostring(S.radBotsOn),
        tostring(S.fireRateOn), CONFIG.FIRE_RATE_MULT, S.fireCount,
        tostring(S.noRecoilOn), S.recoilCount,
        tostring(S.multiJumpOn), math.floor(clamp(CONFIG.JUMP_MAX_COUNT, 2.0, 10.0)), tostring(jumpCurrent),
        tostring(S.aimOn), CONFIG.AIM_PART, CONFIG.AIM_RANGE / 100.0, CONFIG.AIM_FOV_DEG,
        CONFIG.AIM_SMOOTH, S.aimCount, S.aimTraceCount, S.aimBlockedCount, tostring(S.espOn), S.espCount, tostring(UI.visible),
        tostring(mode), tostring(gravity),
        loc and string.format("%.1f", loc.X) or "?",
        loc and string.format("%.1f", loc.Y) or "?",
        loc and string.format("%.1f", loc.Z) or "?",
        tostring(S.autoRotateOn), CONFIG.ROTATE_SPEED, S.rotateCount, S.rotYaw,
        tostring(S.peekOn), S.leanCount, S.flyVert,
        tostring(S.flyPeekOnly), tostring(S.flyActive),
        tostring(S.modelApplied), S.modelName ~= "" and S.modelName or "-",
        tostring(S.danceMoveOn), S.danceMoveCount,
        tostring(S.ammoOn), S.ammoCount, tostring(S.cooldownOn), S.cooldownCount,
        tostring(S.gunSoulOn), S.gunSoulCount, tostring(S.aimWarned), tostring(S.godOn), tostring(S.kamuiOn),
        tostring(S.camSpinOn), (S.kamuiMap and S.kamuiMap ~= "" and S.kamuiMap or "-")))
    log(string.format("god=%s gothits=%d godhook=%s",
        tostring(S.godOn), GOD_HITS, tostring(GOD_HOOK_OK)))

end

local function setSwitch(name, value)
    if name == "fly" then toggleFly(value)
    elseif name == "speed" then toggleGroundSpeed(value)
    elseif name == "bots" then S.botsOn = value; S.botWait = CONFIG.BOT_INTERVAL
    elseif name == "radbots" then S.radBotsOn = value; S.radBotWait = CONFIG.BOT_INTERVAL
    elseif name == "firerate" then toggleFireRate(value)
    elseif name == "norecoil" then toggleNoRecoil(value)
    elseif name == "multijump" then toggleMultiJump(value)
    elseif name == "aim" then toggleAim(value)
    elseif name == "esp" then toggleEsp(value)
    elseif name == "autorotate" then toggleAutoRotate(value)
    elseif name == "camspin" then toggleCamSpin(value)
    elseif name == "flypeek" then toggleFlyPeekOnly(value)
    elseif name == "peek" then togglePeek(value)
    elseif name == "dancemove" then toggleDanceMove(value)
    elseif name == "ammo" then toggleInfiniteAmmo(value)
    elseif name == "god" then toggleGod(value)
    elseif name == "cooldown" then toggleNoCooldown(value)
    elseif name == "gunsoul" then toggleGunSoul(value)
    elseif name == "eva" then toggleEva(value)
    elseif name == "probe" and value then probeFeatures()
    elseif name == "ui" and value then openUI()
    end
end

local function ipcTick()
    local f = io.open(MOD_DIR .. "dev_command.txt", "r")
    if not f then return end
    local cmd = f:read("*a") or ""
    f:close()
    local w = io.open(MOD_DIR .. "dev_command.txt", "w")
    if w then w:write(""); w:close() end
    cmd = cmd:match("^%s*(.-)%s*$") or ""
    if cmd == "" then return end
    if cmd ~= "status" then log("CMD " .. cmd:sub(1, 180)) end

    if cmd == "status" then status()
    elseif cmd == "toggle" then toggleFly()
    elseif cmd == "speed" then toggleGroundSpeed()
    elseif cmd == "spawn" then spawnWave("bot"); spawnWave("rad")
    elseif cmd == "ai" then probeAi()
    elseif cmd == "botprop" then probeBotProps()
    elseif cmd == "gear" then probeGear()
    else
        local name, value = cmd:match("^set%s+(%S+)%s+(%S+)$")
        if name then
            local n = tonumber(value)
            if name == "flyspeed" and n then CONFIG.FLY_SPEED = clamp(n, 500, 30000)
            elseif name == "movespeed" and n then CONFIG.MOVE_SPEED_MULT = clamp(n, 1, 20)
            elseif name == "botinterval" and n then CONFIG.BOT_INTERVAL = clamp(n, 0.5, 30)
            elseif name == "firerate" and n then CONFIG.FIRE_RATE_MULT = clamp(n, 0.25, 10); applyFireRate()
            elseif name == "jumpcount" and n then CONFIG.JUMP_MAX_COUNT = clamp(n, 2, 10); if S.multiJumpOn then applyMultiJump(getPawn(getPC())) end
            elseif name == "aimrange" and n then CONFIG.AIM_RANGE = clamp(n, 10, 1000) * 100.0
            elseif name == "aimfov" and n then CONFIG.AIM_FOV_DEG = clamp(n, 1, 180)
            elseif name == "aimsmooth" and n then CONFIG.AIM_SMOOTH = clamp(n, 1, 30)
            elseif name == "esprange" and n then CONFIG.ESP_MAX_DISTANCE = clamp(n, 20, 2000) * 100.0
            elseif name == "rotatespeed" and n then CONFIG.ROTATE_SPEED = clamp(n, 10, 720)
            elseif (value == "on" or value == "off") then setSwitch(name, value == "on")
            end
        elseif cmd == "rotprobe" then rotProbe()
        elseif cmd == "danceprobe" then
            local pc2 = getPC()
            if pc2 then danceProbe(pc2, pc2:K2_GetPawn()) end
    elseif cmd:match("^kamui") then
            local sub, rest = cmd:match("^kamui%s+(%S+)%s*(.*)$")
            if sub == "record" then kamuiRecord(rest)
            elseif sub == "list" then kamuiList()
            elseif sub == "del" then kamuiRemove(rest)
            elseif sub == "goto" then kamuiGoTo(rest)
            elseif sub == "on" then toggleKamui(true, rest)
            elseif sub == "off" then toggleKamui(false)
            else log("KAMUI cmd? " .. cmd) end
        elseif cmd:sub(1, 4) == "lua " then
            local fn, err = load(cmd:sub(5), "dev_command")
            if not fn then log("lua load error: " .. tostring(err)) return end
            local ok, runErr = pcall(fn)
            if not ok then log("lua run error: " .. tostring(runErr)) end
        end
    end
end







local FX_CANDIDATES = {
    "ImpactFX", "ImpactEffect", "ImpactParticle", "ImpactParticles", "Impact", "ImpactType",
    "HitEffect", "HitFX", "HitParticle", "BulletImpact", "BulletImpactFX",
    "ImpactDecal", "ImpactDecalMaterial", "HitDecal", "HitDecalMaterial", "DecalMaterial",
    "MuzzleFX", "MuzzleEffect", "MuzzleFlash", "MuzzleParticle", "MuzzleSocket",
    "TrailFX", "TracerFX", "TracerEffect", "Tracer", "ShellEjectFX", "CasingFX",
    "FireFX", "ShotFX", "DamageFX", "SurfaceType", "FXImpact", "WeaponFX",
}

local WEAPON_REF_KEYS = {
    "WeaponDefinition", "Definition", "WeaponData", "Data", "Def", "WeaponDef",
}

local PAWN_WEAPON_KEYS = {
    "CurrentWeapon", "EquippedWeapon", "ActiveWeapon", "Weapon", "HeldWeapon", "WeaponActor",
}

local fxReconDone = false
local fxReconRuns = 0

local function describe(v)
    if v == nil then return "nil" end
    local kind = type(v)
    if kind == "userdata" then
        local okN, n = pcall(function() return v:GetFullName() end)
        return "obj:" .. (okN and tostring(n) or "?")
    end
    return kind .. ":" .. tostring(v)
end

local function probeKeys(obj, keys, tag)
    for _, key in ipairs(keys) do
        local ok, v = pcall(function() return obj[key] end)
        if ok and v ~= nil then
            log("FX RECON " .. tag .. " . " .. key .. " = " .. describe(v))
        end
    end
end

local function fxRecon()
    fxReconRuns = fxReconRuns + 1
    local okAll, errAll = pcall(function()
        
        local function dumpClass(cls, limit)
            local ok, list = pcall(function() return FindAllOf(cls) end)
            if not ok or not list then
                log("FX RECON " .. cls .. " none")
                return
            end
            local names, total = {}, 0
            for _, o in pairs(list) do
                if isValid(o) then
                    total = total + 1
                    local okN, full = pcall(function() return o:GetFullName() end)
                    if okN and full and #names < limit then names[#names + 1] = full end
                end
            end
            log("FX RECON " .. cls .. " total=" .. total)
            for i = 1, #names do log("FX " .. cls .. " " .. i .. " " .. names[i]) end
        end
        dumpClass("ParticleSystem", 90)
        dumpClass("NiagaraSystem", 40)

        
        local defs = FindAllOf("MetroWeaponDefinition")
        if defs then
            local count, sample, cls = {}, {}, {}
            local scanned = 0
            for _, wd in pairs(defs) do
                if isValid(wd) then
                    scanned = scanned + 1
                    if scanned <= 40 then
                        for _, key in ipairs(FX_CANDIDATES) do
                            local ok, v = pcall(function() return wd[key] end)
                            if ok and v ~= nil then
                                local okV, alive = pcall(function() return v:IsValid() end)
                                if okV and alive then
                                    count[key] = (count[key] or 0) + 1
                                    if sample[key] == nil then
                                        local okN, full = pcall(function() return v:GetFullName() end)
                                        local okC, c = pcall(function() return v:GetClass():GetFullName() end)
                                        sample[key] = (okN and tostring(full) or "?")
                                        cls[key] = (okC and tostring(c) or "?")
                                    end
                                end
                            end
                        end
                    end
                end
            end
            log("FX RECON defs scanned=" .. scanned)
            for _, key in ipairs(FX_CANDIDATES) do
                if count[key] then
                    log("FX DEF " .. key .. " x" .. count[key] .. " class=" .. tostring(cls[key]) .. " sample=" .. tostring(sample[key]))
                end
            end
        end
        fxReconDone = true
    end)
    if not okAll then log("FX RECON error: " .. tostring(errAll)) end
end



local fxDumped = false
local function fxDumpInMatch()
    if fxDumped then return end
    local pc = getPC()
    local pawn = pc and getPawn(pc) or nil
    if not pawn or not isValid(pawn) then return end
    fxDumped = true
    local okAll, errAll = pcall(function()
        local okPN, pn = pcall(function() return pawn:GetFullName() end)
        log("FX MATCH pawn=" .. (okPN and tostring(pn) or "?"))

        
        for _, key in ipairs(PAWN_WEAPON_KEYS) do
            local ok, v = pcall(function() return pawn[key] end)
            if ok and v ~= nil then
                local okV, alive = pcall(function() return v:IsValid() end)
                if okV and alive then
                    local okN, full = pcall(function() return v:GetFullName() end)
                    local okC, c = pcall(function() return v:GetClass():GetFullName() end)
                    log("FX MATCH pawn." .. key .. " = " .. tostring(okN and full or "?") .. " class=" .. tostring(okC and c or "?"))
                    for _, k2 in ipairs(FX_CANDIDATES) do
                        local ok2, v2 = pcall(function() return v[k2] end)
                        if ok2 and v2 ~= nil then
                            local okV2, alive2 = pcall(function() return v2:IsValid() end)
                            if okV2 and alive2 then
                                local okN2, f2 = pcall(function() return v2:GetFullName() end)
                                log("FX MATCH   ." .. k2 .. " = " .. tostring(okN2 and f2 or "?"))
                            end
                        end
                    end
                end
            end
        end

        
        local okP, comps = pcall(function() return FindAllOf("ParticleSystemComponent") end)
        if okP and comps then
            local n = 0
            for _, c in pairs(comps) do
                if isValid(c) and n < 40 then
                    local okO, owner = pcall(function() return c:GetFullName() end)
                    if okO and owner then
                        local low = string.lower(tostring(owner))
                        if string.find(low, "weapon", 1, true) or string.find(low, "gun", 1, true)
                            or string.find(low, "rifle", 1, true) or string.find(low, "pistol", 1, true) then
                            local tmpl = "?"
                            local okT, t = pcall(function() return c.Template end)
                            if okT and t then
                                local okTN, tn = pcall(function() return t:GetFullName() end)
                                if okTN then tmpl = tostring(tn) end
                            end
                            log("FX MATCH psc " .. tostring(owner) .. " template=" .. tmpl)
                            n = n + 1
                        end
                    end
                end
            end
        end

        
        local okA, all = pcall(function() return FindAllOf("ParticleSystem") end)
        if okA and all then
            local total, n = 0, 0
            for _, o in pairs(all) do
                if isValid(o) then
                    total = total + 1
                    if n < 140 then
                        local okN, full = pcall(function() return o:GetFullName() end)
                        if okN and full then
                            n = n + 1
                            log("FX ASSET " .. n .. " " .. tostring(full))
                        end
                    end
                end
            end
            log("FX ASSET total=" .. total)
        end
    end)
    if not okAll then log("FX MATCH error: " .. tostring(errAll)) end
end

LoopInGameThreadWithDelay(1500, function()
    pcall(fxDumpInMatch)
end)



log("Panel loaded: fly=menu only; L=open UI; N=close UI; P=speed; rotate=model")
log("BUILD v69-dancepush")



local okKey, keyErr = pcall(function()
    RegisterKeyBind(Key.P, function() toggleGroundSpeed() end)
    RegisterKeyBind(Key.L, function()
        openUI()
        log("External UI opened")
    end)
    RegisterKeyBind(Key.N, function()
        closeUI()
        log("External UI closed")
    end)
end)
if not okKey then log("RegisterKeyBind failed: " .. tostring(keyErr)) end

LoopInGameThreadWithDelay(CONFIG.TICK_MS, function()
    local okAim, aimErr = pcall(aimTick)
    if not okAim then log("aim error: " .. tostring(aimErr)) end
    local ok, err = pcall(tick)
    if not ok then log("tick error: " .. tostring(err)) end
end)

LoopInGameThreadWithDelay(250, function()
    pcall(function()
        if S.botsOn then
            S.botWait = S.botWait + 0.25
            if S.botWait >= CONFIG.BOT_INTERVAL then
                S.botWait = 0.0
                spawnWave("bot")
            end
        else
            S.botWait = 0.0
        end
        if S.radBotsOn then
            S.radBotWait = S.radBotWait + 0.25
            if S.radBotWait >= CONFIG.BOT_INTERVAL then
                S.radBotWait = 0.0
                spawnWave("rad")
            end
        else
            S.radBotWait = 0.0
        end
    end)
end)

LoopInGameThreadWithDelay(1000, function()
    local ok, err = pcall(applyFireRate)
    if not ok then log("fire rate error: " .. tostring(err)) end
    local okRecoil, recoilErr = pcall(applyNoRecoil)
    if not okRecoil then log("no recoil error: " .. tostring(recoilErr)) end
end)

LoopInGameThreadWithDelay(100, function()
    local ok, err = pcall(espTick)
    if not ok then log("ESP error: " .. tostring(err)) end
end)

LoopInGameThreadWithDelay(1000, function()
    if S.skinBoot then
        
        local p = getPawn(getPC())
        if p then
            S.skinBoot = nil
            local n = 0
            pcall(function()
                n = cosmeticLoadSaved()
                evaEnsureDefault()
            end)
            log("BOT SKIN auto ON restored=" .. tostring(n) .. " pool=" .. #cosmeticPool())
        end
    end
    local ok, err = pcall(applyEvaBots)
    if not ok then log("EVA error: " .. tostring(err)) end
end)


LoopInGameThreadWithDelay(5000, function()
    if not S.evaOn then return end
    if S.skinBoot then return end
    pcall(function()
        local expect = 0
        local f = io.open(COSM_FILE, "r")
        if f then
            for line in f:lines() do
                local p = line:match("^%s*(.-)%s*$")
                if p ~= "" and isBodyMesh(p) then expect = expect + 1 end
            end
            f:close()
        end
        if expect > 0 and #cosmeticPool() < expect then
            cosmeticLoadSaved()
            log("BOT SKIN pool refill -> " .. #cosmeticPool() .. "/" .. expect)
        end
    end)
end)

if CONFIG.DEBUG_IPC then
    LoopInGameThreadWithDelay(300, function() pcall(ipcTick) end)
end

_G.MetroPanel = {
    state = S,
    config = CONFIG,
    ui = UI,
    toggleFly = toggleFly,
    toggleGroundSpeed = toggleGroundSpeed,
    toggleFireRate = toggleFireRate,
    toggleNoRecoil = toggleNoRecoil,
    toggleMultiJump = toggleMultiJump,
    toggleAim = toggleAim,
    toggleEsp = toggleEsp,
    toggleAutoRotate = toggleAutoRotate,
    toggleFlyPeekOnly = toggleFlyPeekOnly,
    togglePeek = togglePeek,
    toggleDanceMove = toggleDanceMove,
    toggleInfiniteAmmo = toggleInfiniteAmmo,
    toggleNoCooldown = toggleNoCooldown,
    toggleGod = toggleGod,
    toggleGunSoul = toggleGunSoul,
    probeFeatures = probeFeatures,
    setFlyVertical = setFlyVertical,
    applyModel = applyModel,
    applyModelBots = applyModelBots,
    toggleEva = toggleEva,
    applyEvaBots = applyEvaBots,
    restoreModel = restoreModel,
    listMeshes = function()
        local names = {}
        for _, entry in ipairs(loadedMeshes()) do names[#names + 1] = entry.name end
        return names
    end,
    spawnWave = spawnWave,
    status = status,
    kamuiPoints = kamuiRead,
    kamuiRecord = kamuiRecord,
    kamuiRemove = kamuiRemove,
    kamuiGoTo = kamuiGoTo,
    kamuiList = kamuiList,
    toggleKamui = toggleKamui,
    toggleCamSpin = toggleCamSpin,
    rotProbe = rotProbe,
    danceProbe = danceProbe,
    kamuiMapFile = KAMUI_MAP_FILE,
}
_G.FreeFly = _G.MetroPanel


do
    local f = io.open(MOD_DIR .. "eva_state.txt", "r")
    local v = "1"
    if f then v = f:read("*a") or "1"; f:close() end
    if v:match("0") then
        S.evaOn = false
    else
        S.evaOn = true
        
        
        S.skinBoot = true
    end
end

openUI()
