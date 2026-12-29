













local TAG = "[SkyImage]"
local MOD_DIR = "D:/Windows-patched/Windows/MetroScenes/Binaries/Win64/ue4ss/Mods/SkyImage/"

local H = require("UEHelpers")

local S = {
    enabled = true,
    applied = false,
    tick = 0,
    
    rs = 0.30,                       
    ray = { R = 4.0, G = 2.0, B = 6.0, A = 1.0 },
    ms = 0.60,                       
    mie = { R = 1.2, G = 1.0, B = 1.4, A = 1.0 },
    ab = 0.02,                       
    abs = { R = 0.02, G = 0.02, B = 0.04, A = 1.0 },
    lum = 1.0,
    multiscatter = 1.0,
    fogOn = 1,
    fog = { R = 0.45, G = 0.55, B = 0.75, A = 1.0 },
    
    bak = nil,
}

local function log(msg) print(TAG .. " " .. tostring(msg)) end

local function trim(s) return (tostring(s):gsub("^%s+", ""):gsub("%s+$", "")) end

local function parseColor(v)
    local r, g, b = v:match("^([%d%.%-]+)%s*,%s*([%d%.%-]+)%s*,%s*([%d%.%-]+)")
    if not r then return nil end
    return { R = tonumber(r), G = tonumber(g), B = tonumber(b), A = 1.0 }
end

local function readConfig()
    local path = MOD_DIR .. "sky_config.ini"
    local f = io.open(path, "r")
    if not f then log("没读到 sky_config.ini") return end
    for line in f:lines() do
        local t = trim(line)
        if t ~= "" and t:sub(1, 1) ~= "#" then
            local k, v = t:match("^([^=]+)=(.+)$")
            if k then
                k = trim(k):lower()
                v = trim(v)
                local n = tonumber(v)
                if k == "enabled" then S.enabled = (v == "1" or v:lower() == "true")
                elseif k == "rayleigh" then local c = parseColor(v) if c then S.ray = c end
                elseif k == "rayleigh_scale" and n then S.rs = n
                elseif k == "mie" then local c = parseColor(v) if c then S.mie = c end
                elseif k == "mie_scale" and n then S.ms = n
                elseif k == "absorption" then local c = parseColor(v) if c then S.abs = c end
                elseif k == "absorption_scale" and n then S.ab = n
                elseif k == "luminance" and n then S.lum = n
                elseif k == "multiscatter" and n then S.multiscatter = n
                elseif k == "fog" then local c = parseColor(v) if c then S.fog = c end
                elseif k == "fog_on" then S.fogOn = (v == "1" and 1 or 0)
                end
            end
        end
    end
    f:close()
end

local function atmospheres()
    local out = {}
    local ok, arr = pcall(FindAllOf, "SkyAtmosphereComponent")
    if ok and type(arr) == "table" then
        for _, c in ipairs(arr) do out[#out + 1] = c end
    end
    return out
end

local function fogs()
    local out = {}
    local ok, arr = pcall(FindAllOf, "ExponentialHeightFogComponent")
    if ok and type(arr) == "table" then
        for _, c in ipairs(arr) do out[#out + 1] = c end
    end
    return out
end

local function snapshot()
    local b = { atmo = {}, fog = {} }
    for i, c in ipairs(atmospheres()) do
        local e = {}
        pcall(function() e.rs = c.RayleighScatteringScale end)
        pcall(function() e.ray = c.RayleighScattering end)
        pcall(function() e.ms = c.MieScatteringScale end)
        pcall(function() e.mie = c.MieScattering end)
        pcall(function() e.ab = c.AbsorptionScale end)
        pcall(function() e.abs = c.Absorption end)
        pcall(function() e.lum = c.SkyLuminanceScale end)
        b.atmo[i] = e
    end
    for i, c in ipairs(fogs()) do
        local e = {}
        pcall(function() e.color = c.FogInscatteringColor end)
        b.fog[i] = e
    end
    return b
end

local function applyAtmo(c)
    pcall(function() c:SetRayleighScatteringScale(S.rs) end)
    pcall(function() c:SetRayleighScattering(S.ray) end)
    pcall(function() c:SetMieScatteringScale(S.ms) end)
    pcall(function() c:SetMieScattering(S.mie) end)
    pcall(function() c:SetAbsorptionScale(S.ab) end)
    pcall(function() c:SetAbsorption(S.abs) end)
    pcall(function() c:SetSkyLuminanceScale(S.lum) end)
    pcall(function() c:SetMultiScatteringFactor(S.multiscatter) end)
end

local function applyFog(c)
    if S.fogOn == 0 then return end
    pcall(function() c:SetFogInscatteringColor(S.fog) end)
    local ok, v = pcall(function() return c.FogInscatteringColor end)
    local same = false
    if ok and v then
        same = (math.abs(v.R - S.fog.R) < 0.02 and math.abs(v.G - S.fog.G) < 0.02 and math.abs(v.B - S.fog.B) < 0.02)
    end
    if not same then
        pcall(function() c.FogInscatteringColor = S.fog end)
        local ok2, v2 = pcall(function() return c.FogInscatteringColor end)
        local s2 = "?"
        if ok2 and v2 then
            pcall(function() s2 = string.format("%.2f/%.2f/%.2f", v2.R, v2.G, v2.B) end)
        end
        log("雾 属性写入结果=" .. s2)
    end
end

local function readback()
    for i, c in ipairs(atmospheres()) do
        local ok, v = pcall(function() return c.RayleighScattering end)
        local s = "?"
        if ok and v then
            pcall(function() s = string.format("%.2f/%.2f/%.2f", v.R, v.G, v.B) end)
        end
        log(string.format("大气%d 当前 Ray=%s 目标=%.2f/%.2f/%.2f", i, s, S.ray.R, S.ray.G, S.ray.B))
    end
    for i, c in ipairs(fogs()) do
        local ok, v = pcall(function() return c.FogInscatteringColor end)
        local s = "?"
        if ok and v then pcall(function() s = string.format("%.2f/%.2f/%.2f", v.R, v.G, v.B) end) end
        log("雾" .. i .. " 当前色=" .. s)
    end
end

local function setSky(on)
    if on then
        readConfig()
        if not S.enabled then log("配置里 enabled=0，跳过") return end
        if not S.bak then S.bak = snapshot() end
        local n = 0
        for _, c in ipairs(atmospheres()) do applyAtmo(c) n = n + 1 end
        for _, c in ipairs(fogs()) do applyFog(c) end
        S.applied = n > 0
        log("SKY ON 大气数量=" .. n)
        readback()
    else
        if S.bak then
            for i, c in ipairs(atmospheres()) do
                local e = S.bak.atmo[i]
                if e then
                    if e.rs then pcall(function() c:SetRayleighScatteringScale(e.rs) end) end
                    if e.ray then pcall(function() c:SetRayleighScattering(e.ray) end) end
                    if e.ms then pcall(function() c:SetMieScatteringScale(e.ms) end) end
                    if e.mie then pcall(function() c:SetMieScattering(e.mie) end) end
                    if e.ab then pcall(function() c:SetAbsorptionScale(e.ab) end) end
                    if e.abs then pcall(function() c:SetAbsorption(e.abs) end) end
                    if e.lum then pcall(function() c:SetSkyLuminanceScale(e.lum) end) end
                end
            end
            for i, c in ipairs(fogs()) do
                local e = S.bak.fog[i]
                if e and e.color then pcall(function() c:SetFogInscatteringColor(e.color) end) end
            end
            log("已还原原版天空")
        end
        S.applied = false
        log("SKY OFF")
    end
end

_G.SkyImage = { setSky = setSky, state = S }

local okKey, keyErr = pcall(function()
    RegisterKeyBind(Key.F8, function() setSky(not S.applied) end)
end)
if not okKey then log("按键注册失败 " .. tostring(keyErr)) end

local lastIni = ""

local function iniText()
    local f = io.open(MOD_DIR .. "sky_config.ini", "r")
    if not f then return "" end
    local data = f:read("*a")
    f:close()
    return data or ""
end

LoopAsync(1200, function()
    S.tick = S.tick + 1
    local h = iniText()
    if h ~= lastIni then
        lastIni = h
        readConfig()
        if S.enabled then
            setSky(true)
        elseif S.applied then
            setSky(false)
        end
    elseif S.enabled and not S.applied then
        if #atmospheres() > 0 then setSky(true) end
    end
    return false
end)

log("BUILD skyimage-2.1 tint+hotreload")
