class Solution {
    /**
     * @param {number} target
     * @param {number[]} position
     * @param {number[]} speed
     * @return {number}
     */
    carFleet(target, position, speed) {
        const cars = position.map((val, index) => ({
            position: val,
            speed: speed[index]
        }))
        cars.sort((a, b) => a.position - b.position);

        let fleet = 0;
        let maxTime = 0

        for(let i = cars.length-1; i >= 0; i-- ) {
            const car = cars[i]
            const time = (target - car.position) / car.speed;
            if(time > maxTime) {
                maxTime = time
                fleet++;
            }
        }

        return fleet;
    }
}
