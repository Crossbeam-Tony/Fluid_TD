# Wave Management Instructions
## Fluid-TD Game System

---

## 🚀 Quick Start Guide

### Step 1: Setup the Complete System
1. **Add CompleteSlugSystemSetup** to any GameObject in your scene
2. **Right-click the component** and select **"Setup Complete System"**
3. **Wait for the setup to complete** (check Console for progress)

### Step 2: Test Your Waves
1. **Right-click CompleteSlugSystemSetup** and select **"Start Test Wave"**
2. **Watch your slugs spawn** and move along the path
3. **Use "Debug System Status"** to check everything is working

---

## 📋 Detailed Instructions

### **Setting Up Waves for the First Time**

#### Option A: Automatic Setup (Recommended)
1. **Create a new GameObject** in your scene
2. **Add the CompleteSlugSystemSetup component**
3. **Right-click the component** → **"Setup Complete System"**
4. **Check the Console** for setup progress messages

#### Option B: Manual Setup
1. **Add SlugTypeGenerator** to a GameObject
2. **Right-click** → **"Generate All Slug Types"**
3. **Add WaveConfigurationGenerator** to a GameObject
4. **Assign slug types** to the generator fields
5. **Right-click** → **"Generate All Waves"**
6. **Right-click** → **"Apply Waves to WaveManager"**

### **Managing Wave Progression**

#### Starting Waves
- **Automatic**: Waves start automatically when you call `WaveManager.StartNextWave()`
- **Manual**: Use the **"Start Test Wave"** context menu option
- **UI Integration**: Connect to your start wave button

#### Wave Types Available
- **Early Game (Waves 1-5)**: 5-10 slugs, 80% Standard, 20% Elite
- **Mid Game (Waves 6-15)**: 10-15 slugs, 60% Standard, 30% Elite, 10% Apex
- **Late Game (Waves 16+)**: 15-20 slugs, 40% Standard, 40% Elite, 20% Apex

#### Specialized Waves
- **Boss Wave**: Features Temporal Loop with support slugs
- **Linking Test Wave**: Multiple Violet Chains to test linking mechanics
- **Speed Test Wave**: Fast Overcharge Kernel slugs

### **Slug Types Included**

#### Early Game Slugs
- **Crimson Drip**: 50 HP, 40 px/s, random length/speed
- **Azure Surge**: 40 HP, 56 px/s, speed reduction on head damage
- **Solar Flare**: 35 HP, 36 px/s, splits on death

#### Mid Game Slugs
- **Obsidian Block**: 60 HP, 32 px/s, high armor, immune to basic guns
- **Verdant Bloom**: 50 HP, 40 px/s, rapid regeneration
- **Violet Chain**: 50 HP, 48 px/s, aggressive linking
- **Spectral Coil**: 50 HP, 40 px/s, phases untouchable

#### Late Game Slugs
- **EMP Weaver**: 60 HP, 28 px/s, armor-shredding pulse
- **Temporal Loop**: 55 HP, 36 px/s, rewinds at 25% HP
- **Vortex Helix**: 50 HP, 52 px/s, trailing vortex effect
- **Overcharge Kernel**: 35 HP, 72 px/s, explodes on death
- **Bio-Swarm Core**: 55 HP, 40 px/s, spawns mini-slugs

### **Context Menu Commands**

#### CompleteSlugSystemSetup
- **"Setup Complete System"**: One-click setup of everything
- **"Test Complete System"**: Verify all components are working
- **"Start Test Wave"**: Spawn the current wave
- **"Debug System Status"**: Check system health
- **"Reset System"**: Clear all waves and slugs

#### SlugTypeGenerator
- **"Generate All Slug Types"**: Create all 12 slug types
- **"Create SlugType Assets"**: Save slug types as assets
- **"Debug Slug Type Stats"**: View detailed slug statistics

#### WaveConfigurationGenerator
- **"Generate All Waves"**: Create 25 waves (1-25)
- **"Apply Waves to WaveManager"**: Load waves into the manager
- **"Create Specialized Waves"**: Add boss and test waves
- **"Debug Wave Configurations"**: View wave details

### **Troubleshooting**

#### Common Issues
1. **"No WaveManager found"**
   - Solution: Run "Setup Complete System" first

2. **"No slug types generated"**
   - Solution: Run "Generate All Slug Types" first

3. **"Waves not spawning"**
   - Check: WaveManager is active and has waves assigned
   - Check: Object pool is initialized

#### Debug Commands
- **"Debug System Status"**: Shows all component states
- **"Test Complete System"**: Validates the entire setup
- **Check Console**: All setup steps log their progress

### **Advanced Configuration**

#### Customizing Wave Difficulty
1. **Edit WaveConfigurationGenerator** script
2. **Modify wave creation methods**:
   - `CreateEarlyGameWave()`
   - `CreateMidGameWave()`
   - `CreateLateGameWave()`
3. **Adjust slug counts, intervals, and distributions**

#### Adding New Slug Types
1. **Add new creation method** to SlugTypeGenerator
2. **Add slug reference** to WaveConfigurationGenerator
3. **Update AssignSlugTypesToGenerator()** method
4. **Regenerate waves**

#### Modifying Wave Rewards
- **Early Game**: 250-450 coins per wave
- **Mid Game**: 630-750 coins per wave
- **Late Game**: 1050-1250 coins per wave
- **Boss Wave**: 500 coins

### **Performance Tips**

#### Object Pooling
- **Pre-allocates** 5 slugs of each type
- **Reduces garbage collection** during gameplay
- **Automatically managed** by SlugObjectPool

#### Wave Timing
- **Early Game**: 5-10 second spawn intervals
- **Mid Game**: 3-7 second spawn intervals
- **Late Game**: 2-5 second spawn intervals

#### Memory Management
- **Slugs are pooled** and reused
- **Waves are generated once** and stored
- **Use "Reset System"** to clear memory if needed

---

## 🎯 Quick Reference

### Essential Commands
```
1. Setup Complete System
2. Start Test Wave
3. Debug System Status
```

### Wave Progression
```
Waves 1-5: Early Game (Crimson Drip, Azure Surge, Solar Flare)
Waves 6-15: Mid Game (+ Obsidian Block, Verdant Bloom, Violet Chain, Spectral Coil)
Waves 16+: Late Game (+ EMP Weaver, Temporal Loop, Vortex Helix, Overcharge Kernel, Bio-Swarm Core)
```

### Slug Stats Summary
```
Crimson Drip: 50 HP, 40 px/s, 5 segments
Azure Surge: 40 HP, 56 px/s, 4 segments
Obsidian Block: 60 HP, 32 px/s, 6 segments, 2.0 armor
Violet Chain: 50 HP, 48 px/s, 5 segments, aggressive linking
Overcharge Kernel: 35 HP, 72 px/s, 4 segments, explodes on death
```

---

## 📞 Support

If you encounter issues:
1. **Check the Console** for error messages
2. **Run "Debug System Status"** to identify problems
3. **Use "Reset System"** and try setup again
4. **Verify all required components** are present in the scene

**Remember**: Always run "Setup Complete System" first before trying to use waves! 